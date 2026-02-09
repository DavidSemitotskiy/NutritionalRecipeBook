using System.Reflection;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Constants;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Utils;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Validators;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddClients(this IServiceCollection services, IConfiguration config)
        {
            var storageConnectionString = config.GetRequiredSection(SectionNames.StorageConnectionString).Value;

            services.AddAzureClients(configureClients =>
            {
                configureClients.AddBlobServiceClient(storageConnectionString);
            });

            return services;
        }

        public static IServiceCollection ConfigureOptions(this IServiceCollection services, IConfiguration config)
        {
            var storageOptionsSection = config.GetRequiredSection(SectionNames.StorageOptions);

            services.Configure<StorageOptions>(storageOptionsSection);

            return services;
        }

        public static IServiceCollection AddValidators(this IServiceCollection services)
        {
            var assembliesToScan = new Assembly[]
            {
                typeof(UpdateRecipePhotoContractValidator).Assembly
            };

            services.AddValidatorsFromAssemblies(assembliesToScan);

            return services;
        }
    }
}