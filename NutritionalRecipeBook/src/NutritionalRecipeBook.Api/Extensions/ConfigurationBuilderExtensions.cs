using NutritionalRecipeBook.Api.Constants;
using NutritionalRecipeBook.Infrastructure.Extensions;

namespace NutritionalRecipeBook.Api.Extensions
{
    public static class ConfigurationBuilderExtensions
    {
        public static IConfigurationBuilder AddOptions(this IConfigurationBuilder configurationBuilder, IConfiguration config)
        {
            var appOptionsFile = config.GetRequiredSection(SectionNames.AppOptionsFile).Value;
            configurationBuilder.AddJsonFile(appOptionsFile);

            return configurationBuilder;
        }

        public static IConfigurationBuilder AddAzureKeyVaultIfEnabled(this IConfigurationBuilder configurationBuilder, IConfiguration config)
        {
            var useKeyVault = config.GetRequiredSection(SectionNames.UseKeyVault).Get<bool>();
            
            if (!useKeyVault)
            {
                return configurationBuilder;
            }

            configurationBuilder.AddAzureKeyVaultConfigurationSource(config);

            return configurationBuilder;
        }
    }
}