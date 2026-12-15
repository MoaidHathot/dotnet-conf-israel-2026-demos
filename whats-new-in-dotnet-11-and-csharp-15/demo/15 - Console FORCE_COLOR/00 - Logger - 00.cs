#:package Microsoft.Extensions.Logging.Console@11.0.1

using Microsoft.Extensions.Logging;

using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
var logger = loggerFactory.CreateLogger("Mordor");

logger.LogInformation("The Ring is safe in the Shire");
logger.LogWarning("Black Riders were spotted near Bree");
logger.LogError("The Ring has been claimed by Sauron");
