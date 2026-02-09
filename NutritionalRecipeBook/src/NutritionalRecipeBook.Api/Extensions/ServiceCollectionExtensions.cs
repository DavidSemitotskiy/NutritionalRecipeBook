using System.Reflection;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using NutritionalRecipeBook.Api.Constants;
using NutritionalRecipeBook.Api.Mapping;
using NutritionalRecipeBook.Application.Attributes;
using NutritionalRecipeBook.Application.Mapping;
using NutritionalRecipeBook.Application.Validators;

namespace NutritionalRecipeBook.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        private const string AccessTokenQueryParameter = "access_token";

        public static IServiceCollection AddCorsPolicies(this IServiceCollection services, IConfiguration config)
        {
            var allowedOrigins = config.GetRequiredSection(SectionNames.AllowedOrigins).Get<string[]>();

            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policyOptions =>
                {
                    policyOptions
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials()
                        .WithOrigins(allowedOrigins);
                });
            });

            return services;
        }

        public static IServiceCollection AddMappings(this IServiceCollection services)
        {
            var assembliesToScan = new Assembly[]
            {
                typeof(CreateRecipeContractMappingProfile).Assembly,
                typeof(RegistrationDTOMappingProfile).Assembly
            };

            services.AddAutoMapper(config =>
            {
                config.AddMaps(assembliesToScan);
            });

            return services;
        }

        public static IServiceCollection AddValidators(this IServiceCollection services)
        {
            var assembliesToScan = new Assembly[]
            {
                typeof(RegistrationDTOValidator).Assembly
            };

            services.AddValidatorsFromAssemblies(assembliesToScan, filter: scanResult =>
            {
                return scanResult.ValidatorType.GetCustomAttribute<ExcludeValidatorAttribute>() == null;
            });

            return services;
        }

        public static IServiceCollection AddBearerAuthentication(this IServiceCollection services)
        {
            services
                .AddAuthentication()
                .AddBearerToken(IdentityConstants.BearerScheme, options =>
                {
                    options.Events = new BearerTokenEvents
                    {
                        OnMessageReceived = async context =>
                        {
                            var accessToken = context.Request.Query[AccessTokenQueryParameter];
                            var path = context.Request.Path;

                            if (path.StartsWithSegments(HubEndpoints.NotificationHubEndpoint) && !string.IsNullOrEmpty(accessToken))
                            {
                                context.Token = accessToken;
                            }

                            await Task.CompletedTask;
                        }
                    };
                });

            return services;
        }
    }
}