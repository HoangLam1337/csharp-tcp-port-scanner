using System.Threading.Tasks;

namespace PortScanner
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var app = new PortScannerApp();
            await app.RunAsync(args);
        }
    }
}