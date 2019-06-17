using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;

namespace Clinic.Api
{
    public static class Program
    {
        public static void Main(string[] args) => WebHost.CreateDefaultBuilder(args).UseStartup<Startup>().Build().Run();
    }
}
