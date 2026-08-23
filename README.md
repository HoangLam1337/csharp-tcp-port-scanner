# C# TCP Port Scanner

A command-line TCP port scanner built with C# and .NET 9 for a Network Programming course project. It supports hostname/IP resolution, port-range scanning, configurable connection timeouts, concurrent scanning, common-service detection, and result export.

> Use this tool only on systems you own or have explicit permission to test.

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Windows, Linux, or macOS

Check the installed SDK:

```bash
dotnet --version
```

## Clone and build

```bash
git clone https://github.com/HoangLam1337/csharp-tcp-port-scanner.git
cd csharp-tcp-port-scanner
dotnet restore
dotnet build
```

## Run

Show the built-in help:

```bash
dotnet run --project PortScanner.csproj -- --help
```

Scan the default range (ports 1-1024):

```bash
dotnet run --project PortScanner.csproj -- -h 127.0.0.1
```

Scan a port range:

```bash
dotnet run --project PortScanner.csproj -- -h 192.168.1.1 -p 1-1000
```

Scan one port:

```bash
dotnet run --project PortScanner.csproj -- -h example.com -p 443
```

Set the timeout and maximum concurrency:

```bash
dotnet run --project PortScanner.csproj -- -h example.com -p 80-443 -t 500 --threads 50
```

Include closed ports in the output:

```bash
dotnet run --project PortScanner.csproj -- -h 127.0.0.1 -p 1-100 --show-closed
```

Export open-port results to a text, CSV, or JSON file:

```bash
dotnet run --project PortScanner.csproj -- -h 127.0.0.1 -p 1-1024 -o results.txt
dotnet run --project PortScanner.csproj -- -h 127.0.0.1 -p 1-1024 -o results.csv
dotnet run --project PortScanner.csproj -- -h 127.0.0.1 -p 1-1024 -o results.json
```

## Command options

| Option | Description | Default |
| --- | --- | --- |
| `-h`, `--host <target>` | Target IPv4 address or hostname (required) | None |
| `-p`, `--ports <range>` | One port or an inclusive range such as `80` or `1-1024` | `1-1024` |
| `-t`, `--timeout <ms>` | TCP connection timeout in milliseconds | `1000` |
| `--threads <number>` | Maximum number of concurrent scans | `100` |
| `-o`, `--output <file>` | Export open ports to `.txt`, `.csv`, or `.json` | No file |
| `--show-closed` | Print closed ports as they are scanned | Disabled |
| `--help` | Display the command-line help | — |

The CLI currently accepts `--top-ports`, but that mode is not yet applied by the scan workflow. Use `-p` with an explicit range in this version.

## Run the compiled application

After `dotnet build`, run the Debug build directly:

```powershell
.\bin\Debug\net9.0\PortScanner.exe -h 127.0.0.1 -p 1-1024
```

On Linux or macOS:

```bash
./bin/Debug/net9.0/PortScanner -h 127.0.0.1 -p 1-1024
```

## Publish a Release build

Example for 64-bit Windows with the .NET runtime installed:

```bash
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

Run it:

```powershell
.\publish\PortScanner.exe -h 127.0.0.1 -p 1-1024
```

## Project structure

```text
PortScanner/
├── Core/
│   ├── PortResult.cs
│   ├── Scanner.cs
│   └── ServiceDetector.cs
├── UI/
│   └── ConsoleApp.cs
├── PortScannerApp.cs
├── Program.cs
├── PortScanner.csproj
└── PortScanner.sln
```

## Detected common services

The scanner labels several well-known TCP ports, including FTP, SSH, SMTP, DNS, HTTP/HTTPS, SMB, MySQL, PostgreSQL, Redis, RDP, VNC, MongoDB, Oracle Database, and NFS.
