using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NutritionalRecipeBook.Infrastructure.Constants;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Repositories;
using NutritionalRecipeBook.Infrastructure.Services;
using NutritionalRecipeBook.Infrastructure.Utils;
using NutritionalRecipeBook.Infrastructure.Wrappers;

namespace NutritionalRecipeBook.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config,
            string environment)
        {
            services.Configure<NutritionixApiOptions>(config.GetRequiredSection(SectionNames.NutritionixApiOptions));
            services.Configure<BlobStorageOptions>(config.GetRequiredSection(SectionNames.BlobStorageOptions));
            services.Configure<UpdatePhotoFunctionOptions>(config.GetRequiredSection(SectionNames.UpdatePhotoFunctionOptions));

            DapperContextConfigurator.Configure();

            services.AddSingleton<IConnectionFactory, SqlConnectionFactory>(serviceProvider =>
            {
                return new SqlConnectionFactory(environment == EnvironmentNames.Production ?
                    config.GetConnectionString(SectionNames.ProdConnection) :
                    config.GetConnectionString(SectionNames.DevConnection));
            });

            // Register stateless services.
            services.AddTransient<INutritionixConverter, NutritionixConverterWrapper>();

            services.AddScoped<IUnitOfWorkService, DapperUnitOfWorkService>();
            services.AddScoped<IRecipeRepository, DapperRecipeRepository>();
            services.AddScoped<IShoppingListRepository, DapperShoppingListRepository>();
            services.AddScoped<ICommentRepository, DapperCommentRepository>();
            services.AddScoped<IRatingRepository, DapperRatingRepository>();
            services.AddScoped<INutritionixHttpClient, NutritionixHttpClientWrapper>();
            services.AddScoped<IUpdatePhotoFunctionHttpClient, UpdatePhotoFunctionHttpClientWrapper>();
            services.AddScoped<INutritionixApiService, NutritionixApiService>();
            services.AddScoped<IUpdatePhotoFunctionService, UpdatePhotoFunctionService>();
            
            services.AddClients(config);

            return services;
        }

        private static IServiceCollection AddClients(this IServiceCollection services, IConfiguration config)
        {
            var blobStorageConnectionString = config.GetRequiredSection(SectionNames.BlobStorageConnectionString).Value;
            
            services.AddAzureClients(configureClients =>
            {
                configureClients.AddBlobServiceClient(blobStorageConnectionString);
            });

            return services;
        }
    }
}