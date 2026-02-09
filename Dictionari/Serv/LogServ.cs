using Microsoft.Extensions.Logging;
namespace Dictionaries.Services
{
    public class LogServ
    {
        public ILogger<LogServ> Logger { get; }
        public LogServ()
        {
            var factory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
            });
            Logger = factory.CreateLogger<LogServ>();
        }
    }
}