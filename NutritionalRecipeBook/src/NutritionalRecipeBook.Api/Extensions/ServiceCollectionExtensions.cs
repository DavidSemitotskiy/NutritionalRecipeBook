using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using FluentValidation;
using NutritionalRecipeBook.Api.Constants;
using NutritionalRecipeBook.Api.Mapping;
using NutritionalRecipeBook.Api.Utils;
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
                typeof(RecipeDTOMappingProfile).Assembly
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
                typeof(RecipeDTOValidator).Assembly
            };

            services.AddValidatorsFromAssemblies(assembliesToScan, filter: scanResult =>
            {
                return scanResult.ValidatorType.GetCustomAttribute<ExcludeValidatorAttribute>() == null;
            });

            return services;
        }

        public static IServiceCollection AddIdentityServerAuthentication(this IServiceCollection services, IConfiguration config)
        {
            var identityServerOptions = config.GetRequiredSection(SectionNames.IdentityServerOptions).Get<IdentityServerOptions>();

            services
                .AddAuthentication()
                .AddJwtBearer(options =>
                {
                    options.Authority = identityServerOptions.Uri;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateAudience = false,
                        ValidIssuer = identityServerOptions.Uri,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = IdentityServerSigningKeyProvider.Get(
                            identityServerOptions.Modulus,
                            identityServerOptions.Exponent),
                    };

                    options.Events = new JwtBearerEvents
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

        public static IServiceCollection AddIdentityServerAuthorization(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy(Policies.ApiPolicy, configurePolicy =>
                {
                    configurePolicy.RequireAuthenticatedUser();
                    configurePolicy.RequireClaim(ClaimTypes.Scope, Scopes.RecipeBookApi);
                });

                options.DefaultPolicy = options.GetPolicy(Policies.ApiPolicy);
            });

            return services;
        }
    }
}