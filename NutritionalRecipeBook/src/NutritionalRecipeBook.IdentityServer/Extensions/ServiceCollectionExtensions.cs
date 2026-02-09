using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Duende.IdentityServer;
using NutritionalRecipeBook.IdentityServer.Constants;
using NutritionalRecipeBook.IdentityServer.Data;
using NutritionalRecipeBook.IdentityServer.Models;
using NutritionalRecipeBook.IdentityServer.Utils;

namespace NutritionalRecipeBook.IdentityServer.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddIdentityServerServices(this IServiceCollection services, IConfiguration config)
        {
            var configurationsConnectionString = config.GetConnectionString(SectionNames.ConfigurationConnection);
            var migrationsAssembly = Assembly.GetExecutingAssembly().GetName().Name;

            services.AddIdentity<ApplicationDbContext, ApplicationUser, IdentityRole<Guid>>(config);

            services
                .AddIdentityServer(options =>
                {
                    options.Events.RaiseErrorEvents = true;
                    options.Events.RaiseInformationEvents = true;
                    options.Events.RaiseFailureEvents = true;
                    options.Events.RaiseSuccessEvents = true;
                    options.EmitStaticAudienceClaim = true;
                })
                .AddDeveloperSigningCredential()
                .AddServerSideSessions()
                .AddAspNetIdentity<ApplicationUser>()
                .AddConfigurationStore(options =>
                {
                    options.ConfigureDbContext = builder =>
                    {
                        builder.UseSqlServer(configurationsConnectionString, sql =>
                        {
                            sql.MigrationsAssembly(migrationsAssembly);
                        });
                    };
                })
                .AddConfigurationStoreCache()
                .AddOperationalStore(options =>
                {
                    options.ConfigureDbContext = builder =>
                    {
                        builder.UseSqlServer(configurationsConnectionString, sql =>
                        {
                            sql.MigrationsAssembly(migrationsAssembly);
                        });
                    };
                });

            return services;
        }

        public static IServiceCollection AddExternalProviders(this IServiceCollection services, IConfiguration config)
        {
            var googleProviderOptions = config.GetRequiredSection(SectionNames.GoogleProviderOptions).Get<ExternalProviderOptions>();

            services.AddAuthentication()
                .AddGoogle(options =>
                {
                    options.SignInScheme = IdentityServerConstants.ExternalCookieAuthenticationScheme;
                    options.ClientId = googleProviderOptions.ClientId;
                    options.ClientSecret = googleProviderOptions.ClientSecret;
                });

            return services;
        }

        private static IServiceCollection AddIdentity<TContext, TUser, TRole>(this IServiceCollection services, IConfiguration config)
            where TUser : class
            where TRole : class
            where TContext : DbContext
        {
            var connectionString = config.GetConnectionString(SectionNames.UsersConnection);
            var identityOptions = config.GetRequiredSection(SectionNames.IdentityOptions).Get<IdentityOptions>();

            services.AddDbContext<TContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            services
                .AddIdentity<TUser, TRole>(options =>
                {
                    options.Password.RequireDigit = identityOptions.Password.RequireDigit;
                    options.Password.RequireUppercase = identityOptions.Password.RequireUppercase;
                    options.Password.RequireLowercase = identityOptions.Password.RequireLowercase;
                    options.Password.RequireNonAlphanumeric = identityOptions.Password.RequireNonAlphanumeric;
                    options.Password.RequiredLength = identityOptions.Password.RequiredLength;

                    options.User.RequireUniqueEmail = identityOptions.User.RequireUniqueEmail;

                    options.SignIn.RequireConfirmedEmail = identityOptions.SignIn.RequireConfirmedEmail;
                })
                .AddEntityFrameworkStores<TContext>()
                .AddDefaultTokenProviders();

            return services;
        }
    }
}