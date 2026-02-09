using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NutritionalRecipeBook.Application.Constants;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Application.Utils;
using NutritionalRecipeBook.Application.Wrappers;

namespace NutritionalRecipeBook.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<EmailSenderOptions>(config.GetSection(SectionNames.EmailSenderOptions));
            services.Configure<ImageStorageOptions>(config.GetSection(SectionNames.ImageStorageOptions));

            // Register stateless services.
            services.AddTransient<IEmailSenderService, EmailSenderService>();
            services.AddTransient<IGuid, GuidWrapper>();
            services.AddTransient<IEncoding, EncodingWrapper>();
            services.AddTransient<IRecipeConverter, RecipeConverterWrapper>();
            services.AddTransient<INutrientsService, NutrientsService>();
            services.AddTransient<IMultimediaService, MultimediaService>();

            services.AddScoped<ISmtpClient, SmtpClientWrapper>();
            services.AddScoped<IUserManager, UserManagerWrapper>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IExportRecipesService, ExportRecipesService>();
            services.AddScoped<IImportRecipesService, ImportRecipesService>();
            services.AddScoped<IRecipeService, RecipeService>();
            services.AddScoped<IShoppingListService, ShoppingListService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IRatingService, RatingService>();

            return services;
        }
    }
}