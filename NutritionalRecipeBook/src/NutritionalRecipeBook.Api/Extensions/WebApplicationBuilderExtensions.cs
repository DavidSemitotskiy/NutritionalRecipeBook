using NLog.Config;
using NLog.Layouts;
using NLog.Targets;
using NLog.Web;
using NutritionalRecipeBook.Api.Constants;

namespace NutritionalRecipeBook.Api.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        private const string AppOptionsFile = "appOptions.json";

        public static WebApplicationBuilder AddOptions(this WebApplicationBuilder builder)
        {
            builder.Configuration.AddJsonFile(AppOptionsFile);

            return builder;
        }

        public static WebApplicationBuilder AddApplicationLogging(
            this WebApplicationBuilder builder,
            IConfiguration config)
        {
            var fileName = config.GetSection(SectionNames.LogFileName).Value;
            var loggingConfiguration = new LoggingConfiguration();

            var fileTarget = new FileTarget("fileTarget")
            {
                FileName = fileName,
                Layout = new JsonLayout
                {
                    Attributes = {
                        new JsonAttribute("timestamp", "${longdate}"),
                        new JsonAttribute("level", "${uppercase:${level}}"),
                        new JsonAttribute("logger", "${logger}"),
                        new JsonAttribute("message", "${message}"),
                        new JsonAttribute("exception", "${exception:format=ToString}")
                    }
                }
            };

            var consoleTarget = new ConsoleTarget("consoleTarget");

            loggingConfiguration.AddTarget(fileTarget);
            loggingConfiguration.AddTarget(consoleTarget);

            var minLevel = builder.Environment.IsDevelopment() ?
                NLog.LogLevel.Debug :
                NLog.LogLevel.Info;

            loggingConfiguration.AddRule(minLevel, NLog.LogLevel.Fatal, fileTarget);
            loggingConfiguration.AddRule(minLevel, NLog.LogLevel.Fatal, consoleTarget);

            builder.Logging
                .ClearProviders()
                .AddNLog(loggingConfiguration);

            return builder;
        }
    }
}