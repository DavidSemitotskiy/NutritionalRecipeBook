using Microsoft.Extensions.Configuration;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using NutritionalRecipeBook.Infrastructure.Constants;
using NutritionalRecipeBook.Infrastructure.Utils;

namespace NutritionalRecipeBook.Infrastructure.Extensions
{
    public static class ConfigurationBuilderExtensions
    {
        public static IConfigurationBuilder AddAzureKeyVaultConfigurationSource(this IConfigurationBuilder configurationBuilder, IConfiguration config)
        {
            var keyVaultOptions = config.GetRequiredSection(SectionNames.KeyVaultOptions).Get<KeyVaultOptions>();
            var tokenCredential = AzureClientsTokenProvider.Get();
            
            configurationBuilder.AddAzureKeyVault(new Uri(keyVaultOptions.Uri), tokenCredential, new AzureKeyVaultConfigurationOptions
            {
                ReloadInterval = TimeSpan.FromMinutes(keyVaultOptions.ReloadIntervalInMinutes)
            });

            return configurationBuilder;
        }
    }
}