using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NutritionalRecipeBook.Domain.Entities;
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

            var connectionString = environment == EnvironmentNames.Production ?
                config.GetConnectionString(SectionNames.ProdConnection) :
                config.GetConnectionString(SectionNames.DevConnection);

            services.AddDbContext<ApplicationContext>(builder => builder.UseSqlServer(connectionString));
            services.AddIdentityProvider<User, ApplicationContext>(config);

            // Register stateless services.
            services.AddTransient<INutritionixConverter, NutritionixConverterWrapper>();

            services.AddScoped<IUnitOfWorkService, UnitOfWorkService>();
            services.AddScoped<IRecipeRepository, RecipeRepository>();
            services.AddScoped<IShoppingListRepository, ShoppingListRepository>();
            services.AddScoped<INutritionixHttpClient, NutritionixHttpClientWrapper>();
            services.AddScoped<IUpdatePhotoFunctionHttpClient, UpdatePhotoFunctionHttpClientWrapper>();
            services.AddScoped<INutritionixApiService, NutritionixApiService>();
            services.AddScoped<IUpdatePhotoFunctionService, UpdatePhotoFunctionService>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<IRatingRepository, RatingRepository>();

            services.AddClients(config);

            return services;
        }

        private static IServiceCollection AddIdentityProvider<TUser, TContext>(this IServiceCollection services, IConfiguration config)
            where TUser : class
            where TContext : DbContext
        {
            var identityOptions = config.GetRequiredSection(SectionNames.IdentityOptions).Get<IdentityOptions>();

            services
                .AddIdentityCore<TUser>(options =>
                    {
                        options.Password.RequireDigit = identityOptions.Password.RequireDigit;
                        options.Password.RequireUppercase = identityOptions.Password.RequireUppercase;
                        options.Password.RequireLowercase = identityOptions.Password.RequireLowercase;
                        options.Password.RequireNonAlphanumeric = identityOptions.Password.RequireNonAlphanumeric;
                        options.Password.RequiredLength = identityOptions.Password.RequiredLength;

                        options.Tokens.EmailConfirmationTokenProvider = identityOptions.Tokens.EmailConfirmationTokenProvider;

                        options.User.RequireUniqueEmail = identityOptions.User.RequireUniqueEmail;

                        options.SignIn.RequireConfirmedEmail = identityOptions.SignIn.RequireConfirmedEmail;
                    })
                .AddEntityFrameworkStores<TContext>()
                .AddTokenProvider(identityOptions.Tokens.EmailConfirmationTokenProvider, typeof(EmailTokenProvider<User>));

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