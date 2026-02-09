using NutritionalRecipeBook.IdentityServer.Constants;

namespace NutritionalRecipeBook.IdentityServer.Extensions
{
    public static class ConfigurationBuilderExtensions
    {
        public static IConfigurationBuilder AddApplicationOptions(this IConfigurationBuilder configurationBuilder, IConfiguration config)
        {
            var applicationOptionsFile = config.GetRequiredSection(SectionNames.ApplicationOptionsFile).Value;
            configurationBuilder.AddJsonFile(applicationOptionsFile);

            return configurationBuilder;
        }
    }
}