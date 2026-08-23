using System;

namespace PortScanner.Core
{
    public class PortResult
    {
        public int Port { get; set; }
        public bool IsOpen { get; set; }
        public string ServiceName { get; set; }
        public DateTime ScanTime { get; set; }
        public int ResponseTime { get; set; } // milliseconds

        public PortResult(int port, bool isOpen, string serviceName = "Unknown", int responseTime = 0)
        {
            Port = port;
            IsOpen = isOpen;
            ServiceName = serviceName;
            ScanTime = DateTime.Now;
            ResponseTime = responseTime;
        }

        public override string ToString()
        {
            if (IsOpen)
                return $"Port {Port} - OPEN ({ServiceName}) - Response: {ResponseTime}ms";
            else
                return $"Port {Port} - CLOSED";
        }
    }
}