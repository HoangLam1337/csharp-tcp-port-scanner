using System.Collections.Generic;

namespace PortScanner.Core
{
    public static class ServiceDetector
    {
        private static readonly Dictionary<int, string> CommonPorts = new Dictionary<int, string>
        {
            {20, "FTP-DATA"}, {21, "FTP"}, {22, "SSH"}, {23, "Telnet"},
            {25, "SMTP"}, {53, "DNS"}, {80, "HTTP"}, {110, "POP3"},
            {143, "IMAP"}, {443, "HTTPS"}, {445, "SMB"}, {3306, "MySQL"},
            {3389, "RDP"}, {5432, "PostgreSQL"}, {6379, "Redis"}, {8080, "HTTP-Proxy"},
            {27017, "MongoDB"}, {5900, "VNC"}, {1521, "OracleDB"}, {2049, "NFS"}
        };

        public static string GetServiceName(int port)
        {
            return CommonPorts.ContainsKey(port) ? CommonPorts[port] : "Unknown";
        }

        public static Dictionary<int, string> GetCommonPorts()
        {
            return new Dictionary<int, string>(CommonPorts);
        }
    }
}