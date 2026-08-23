using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using PortScanner.Core;
using PortScanner.UI;

namespace PortScanner
{
    public class PortScannerApp
    {
        public async Task RunAsync(string[] args)
        {
            // Parse arguments
            var options = ParseArguments(args);

            if (options == null || options.ShowHelp)
            {
                ConsoleApp.ShowHelp();
                return;
            }

            // Display banner
            ConsoleApp.ShowBanner();

            // Initialize scanner
            var scanner = new Scanner
            {
                Timeout = options.Timeout
            };

            // Display scan info
            ConsoleApp.ShowScanInfo(options);

            // Progress tracking
            int totalPorts = options.EndPort - options.StartPort + 1;
            int scannedPorts = 0;
            var openPorts = new List<PortResult>();

            // Event handlers
            scanner.PortScanned += (sender, result) =>
            {
                scannedPorts++;

                if (result.IsOpen)
                {
                    lock (openPorts)
                    {
                        openPorts.Add(result);
                        ConsoleApp.ShowOpenPort(result);
                    }
                }
                else if (options.ShowClosed)
                {
                    ConsoleApp.ShowClosedPort(result);
                }

                // Progress bar
                if (scannedPorts % 50 == 0 || scannedPorts == totalPorts)
                {
                    ConsoleApp.ShowProgress(scannedPorts, totalPorts);
                }
            };

            scanner.ScanStatusChanged += (sender, status) =>
            {
                ConsoleApp.ShowStatus(status);
            };

            // Start scan
            var stopwatch = Stopwatch.StartNew();

            try
            {
                await scanner.ScanRangeAsync(options.Host, options.StartPort, options.EndPort, options.MaxThreads);
            }
            catch (Exception ex)
            {
                ConsoleApp.ShowError(ex.Message);
                return;
            }

            stopwatch.Stop();

            // Display summary
            ConsoleApp.ShowSummary(openPorts, totalPorts, stopwatch.Elapsed, options.Host);

            // Export results if user specified output file
            if (!string.IsNullOrEmpty(options.OutputFile))
            {
                ExportResults(openPorts, options);
            }
        }

        private ScanOptions ParseArguments(string[] args)
        {
            var options = new ScanOptions();

            if (args.Length == 0)
            {
                options.ShowHelp = true;
                return options;
            }

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i].ToLower())
                {
                    case "-h":
                    case "--host":
                        if (i + 1 < args.Length)
                            options.Host = args[++i];
                        break;

                    case "-p":
                    case "--ports":
                        if (i + 1 < args.Length)
                        {
                            var portRange = args[++i].Split('-');
                            if (portRange.Length == 2)
                            {
                                int startPort, endPort;
                                if (int.TryParse(portRange[0], out startPort))
                                    options.StartPort = startPort;
                                if (int.TryParse(portRange[1], out endPort))
                                    options.EndPort = endPort;
                            }
                            else if (portRange.Length == 1)
                            {
                                int singlePort;
                                if (int.TryParse(portRange[0], out singlePort))
                                {
                                    options.StartPort = singlePort;
                                    options.EndPort = singlePort;
                                }
                            }
                        }
                        break;

                    case "-t":
                    case "--timeout":
                        if (i + 1 < args.Length)
                        {
                            int timeoutValue;
                            if (int.TryParse(args[++i], out timeoutValue))
                                options.Timeout = timeoutValue;
                        }
                        break;

                    case "--threads":
                        if (i + 1 < args.Length)
                        {
                            int threadsValue;
                            if (int.TryParse(args[++i], out threadsValue))
                                options.MaxThreads = threadsValue;
                        }
                        break;

                    case "-o":
                    case "--output":
                        if (i + 1 < args.Length)
                            options.OutputFile = args[++i];
                        break;

                    case "--show-closed":
                        options.ShowClosed = true;
                        break;

                    case "--top-ports":
                        options.TopPortsOnly = true;
                        break;

                    case "--help":
                        options.ShowHelp = true;
                        return options;
                }
            }

            // Validate
            if (string.IsNullOrEmpty(options.Host))
            {
                ConsoleApp.ShowError("Host is required. Use -h or --host");
                return null;
            }

            return options;
        }

        private void ExportResults(List<PortResult> results, ScanOptions options)
        {
            try
            {
                string extension = System.IO.Path.GetExtension(options.OutputFile).ToLower();

                using (var writer = new System.IO.StreamWriter(options.OutputFile))
                {
                    if (extension == ".json")
                    {
                        writer.WriteLine("[");
                        for (int i = 0; i < results.Count; i++)
                        {
                            var r = results[i];
                            writer.WriteLine("  {");
                            writer.WriteLine($"    \"port\": {r.Port},");
                            writer.WriteLine($"    \"status\": \"open\",");
                            writer.WriteLine($"    \"service\": \"{r.ServiceName}\",");
                            writer.WriteLine($"    \"responseTime\": {r.ResponseTime}");
                            writer.Write("  }");
                            if (i < results.Count - 1) writer.WriteLine(",");
                            else writer.WriteLine();
                        }
                        writer.WriteLine("]");
                    }
                    else if (extension == ".csv")
                    {
                        writer.WriteLine("Port,Status,Service,ResponseTime");
                        foreach (var r in results)
                        {
                            writer.WriteLine($"{r.Port},OPEN,{r.ServiceName},{r.ResponseTime}");
                        }
                    }
                    else // .txt
                    {
                        writer.WriteLine($"Port Scan Report - {options.Host}");
                        writer.WriteLine($"Scan Date: {DateTime.Now}");
                        writer.WriteLine($"Port Range: {options.StartPort}-{options.EndPort}");
                        writer.WriteLine(new string('=', 60));
                        writer.WriteLine();

                        foreach (var r in results)
                        {
                            writer.WriteLine($"Port {r.Port}/tcp\tOPEN\t{r.ServiceName}\t{r.ResponseTime}ms");
                        }
                    }
                }

                ConsoleApp.ShowSuccess($"Results exported to: {options.OutputFile}");
            }
            catch (Exception ex)
            {
                ConsoleApp.ShowError($"Export failed: {ex.Message}");
            }
        }
    }
}