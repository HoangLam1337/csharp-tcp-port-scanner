using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace PortScanner.Core
{
    public class Scanner
    {
        public event EventHandler<PortResult> PortScanned;
        public event EventHandler<string> ScanStatusChanged;
        public event EventHandler<int> ScanProgressChanged;

        private int _timeout = 1000; // Default 1 second
        private CancellationTokenSource _cancellationTokenSource;

        public int Timeout
        {
            get => _timeout;
            set => _timeout = value > 0 ? value : 1000;
        }

        /// <summary>
        /// Quét một port cụ thể
        /// </summary>
        public async Task<PortResult> ScanPortAsync(string host, int port)
        {
            Stopwatch sw = Stopwatch.StartNew();

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    // Thiết lập timeout
                    var connectTask = client.ConnectAsync(host, port);
                    var timeoutTask = Task.Delay(_timeout);

                    var completedTask = await Task.WhenAny(connectTask, timeoutTask);

                    if (completedTask == connectTask && !connectTask.IsFaulted)
                    {
                        sw.Stop();
                        string serviceName = ServiceDetector.GetServiceName(port);
                        return new PortResult(port, true, serviceName, (int)sw.ElapsedMilliseconds);
                    }
                    else
                    {
                        // Timeout hoặc không kết nối được
                        return new PortResult(port, false);
                    }
                }
            }
            catch (SocketException)
            {
                // Port đóng hoặc host không tồn tại
                return new PortResult(port, false);
            }
            catch (Exception ex)
            {
                ScanStatusChanged?.Invoke(this, $"Error scanning port {port}: {ex.Message}");
                return new PortResult(port, false);
            }
        }

        /// <summary>
        /// Quét dải port với đa luồng
        /// </summary>
        public async Task<List<PortResult>> ScanRangeAsync(string host, int startPort, int endPort, int maxThreads = 100)
        {
            List<PortResult> results = new List<PortResult>();
            _cancellationTokenSource = new CancellationTokenSource();
            var token = _cancellationTokenSource.Token;

            // Validate input
            if (!IPAddress.TryParse(host, out IPAddress ipAddress))
            {
                try
                {
                    IPHostEntry hostEntry = await Dns.GetHostEntryAsync(host);
                    ipAddress = hostEntry.AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
                    if (ipAddress == null)
                    {
                        ScanStatusChanged?.Invoke(this, "Cannot resolve hostname to IPv4 address");
                        return results;
                    }
                    host = ipAddress.ToString();
                }
                catch (Exception ex)
                {
                    ScanStatusChanged?.Invoke(this, $"DNS resolution failed: {ex.Message}");
                    return results;
                }
            }

            ScanStatusChanged?.Invoke(this, $"Starting scan on {host} from port {startPort} to {endPort}");

            int totalPorts = endPort - startPort + 1;
            int scannedPorts = 0;

            // Sử dụng SemaphoreSlim để giới hạn số luồng đồng thời
            using (SemaphoreSlim semaphore = new SemaphoreSlim(maxThreads))
            {
                List<Task> tasks = new List<Task>();

                for (int port = startPort; port <= endPort; port++)
                {
                    if (token.IsCancellationRequested)
                        break;

                    int currentPort = port; // Capture port value

                    await semaphore.WaitAsync(token);

                    var task = Task.Run(async () =>
                    {
                        try
                        {
                            var result = await ScanPortAsync(host, currentPort);

                            lock (results)
                            {
                                results.Add(result);
                                scannedPorts++;

                                // Update progress
                                int progress = (scannedPorts * 100) / totalPorts;
                                ScanProgressChanged?.Invoke(this, progress);

                                // Raise event for each scanned port
                                PortScanned?.Invoke(this, result);
                            }
                        }
                        finally
                        {
                            semaphore.Release();
                        }
                    }, token);

                    tasks.Add(task);
                }

                await Task.WhenAll(tasks);
            }

            ScanStatusChanged?.Invoke(this, $"Scan completed. Found {results.Count(r => r.IsOpen)} open ports");

            return results.OrderBy(r => r.Port).ToList();
        }

        /// <summary>
        /// Hủy quá trình quét
        /// </summary>
        public void CancelScan()
        {
            _cancellationTokenSource?.Cancel();
            ScanStatusChanged?.Invoke(this, "Scan cancelled by user");
        }

        /// <summary>
        /// Quét các port phổ biến nhất
        /// </summary>
        public async Task<List<PortResult>> ScanCommonPortsAsync(string host, int maxThreads = 50)
        {
            var commonPorts = ServiceDetector.GetCommonPorts();
            var commonPortNumbers = commonPorts.Keys.ToList();
            int minPort = commonPortNumbers.Min();
            int maxPort = commonPortNumbers.Max();

            var allResults = await ScanRangeAsync(host, minPort, maxPort, maxThreads);

            // Chỉ trả về các port phổ biến
            return allResults.Where(r => commonPorts.ContainsKey(r.Port)).ToList();
        }
    }
}