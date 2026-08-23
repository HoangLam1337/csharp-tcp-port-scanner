using System;
using System.Collections.Generic;
using System.Linq;
using PortScanner.Core;

namespace PortScanner.UI
{
    public class ConsoleApp
    {
        public static void ShowBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
 ____            _     ____                                  
|  _ \ ___  _ __| |_  / ___|  ___ __ _ _ __  _ __   ___ _ __ 
| |_) / _ \| '__| __| \___ \ / __/ _` | '_ \| '_ \ / _ \ '__|
|  __/ (_) | |  | |_   ___) | (_| (_| | | | | | | |  __/ |   
|_|   \___/|_|   \__| |____/ \___\__,_|_| |_|_| |_|\___|_|   
                                                              
            Network Programming Project - v1.0
            Developed by: [Your Name]
            ");
            Console.ResetColor();
        }

        public static void ShowHelp()
        {
            Console.WriteLine(@"
Usage: portscan [OPTIONS]

Required:
  -h, --host <target>       Target host (IP or domain)

Optional:
  -p, --ports <range>       Port range (e.g., 1-1024, 80, 1-65535)
                            Default: 1-1024
  -t, --timeout <ms>        Connection timeout in milliseconds
                            Default: 1000
  --threads <num>           Max concurrent threads
                            Default: 100
  -o, --output <file>       Output file (txt, csv, json)
  --show-closed             Show closed ports
  --top-ports               Scan only common ports
  --help                    Show this help message

Examples:
  portscan -h 192.168.1.1 -p 1-1000
  portscan -h example.com -p 80-443 -t 500 --threads 50
  portscan -h 10.0.0.1 --top-ports -o results.txt
  portscan -h scanme.nmap.org -p 1-65535 --show-closed
");
        }

        public static void ShowProgress(int current, int total)
        {
            int percentage = (current * 100) / total;
            int barWidth = 40;
            int filledWidth = (percentage * barWidth) / 100;

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\r[");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(new string('█', filledWidth));

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(new string('░', barWidth - filledWidth));
            Console.Write($"] {percentage}% ({current}/{total})");

            Console.ResetColor();
        }

        public static void ShowSummary(List<PortResult> openPorts, int totalPorts, TimeSpan elapsed, string host)
        {
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine("                      SCAN SUMMARY                         ");
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.ResetColor();

            Console.WriteLine($"\nTarget Host:        {host}");
            Console.WriteLine($"Total Ports Scanned: {totalPorts}");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Open Ports Found:    {openPorts.Count}");
            Console.ResetColor();

            Console.WriteLine($"Scan Duration:       {elapsed.TotalSeconds:F2} seconds");
            Console.WriteLine($"Scan Speed:          {totalPorts / elapsed.TotalSeconds:F2} ports/sec");

            if (openPorts.Any())
            {
                Console.WriteLine("\n┌─────────┬──────────┬─────────────────┬──────────────┐");
                Console.WriteLine("│  Port   │  Status  │    Service      │  Response    │");
                Console.WriteLine("├─────────┼──────────┼─────────────────┼──────────────┤");

                foreach (var port in openPorts.OrderBy(p => p.Port))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"│ {port.Port,-7} │ OPEN     │ {port.ServiceName,-15} │ {port.ResponseTime,-10}ms │");
                    Console.ResetColor();
                }

                Console.WriteLine("└─────────┴──────────┴─────────────────┴──────────────┘");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[!] No open ports found.");
                Console.ResetColor();
            }

            Console.WriteLine($"\nScan completed at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine();
        }

        public static void ShowScanInfo(ScanOptions options)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n[*] Starting scan on {options.Host}");
            Console.WriteLine($"[*] Port range: {options.StartPort}-{options.EndPort}");
            Console.WriteLine($"[*] Timeout: {options.Timeout}ms");
            Console.WriteLine($"[*] Threads: {options.MaxThreads}");
            Console.WriteLine($"[*] Scan started at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n");
            Console.ResetColor();
        }

        public static void ShowOpenPort(PortResult result)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[+] Port {result.Port}/tcp open  {result.ServiceName,-15} ({result.ResponseTime}ms)");
            Console.ResetColor();
        }

        public static void ShowClosedPort(PortResult result)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"[-] Port {result.Port}/tcp closed");
            Console.ResetColor();
        }

        public static void ShowStatus(string status)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[!] {status}");
            Console.ResetColor();
        }

        public static void ShowError(string error)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] {error}");
            Console.ResetColor();
        }

        public static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[+] {message}");
            Console.ResetColor();
        }
    }

    public class ScanOptions
    {
        public string Host { get; set; }
        public int StartPort { get; set; } = 1;
        public int EndPort { get; set; } = 1024;
        public int Timeout { get; set; } = 1000;
        public int MaxThreads { get; set; } = 100;
        public string OutputFile { get; set; }
        public bool ShowClosed { get; set; } = false;
        public bool TopPortsOnly { get; set; } = false;
        public bool ShowHelp { get; set; } = false;
    }
}