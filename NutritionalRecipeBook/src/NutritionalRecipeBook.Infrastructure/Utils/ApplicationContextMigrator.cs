using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NutritionalRecipeBook.Infrastructure.Services;

namespace NutritionalRecipeBook.Infrastructure.Utils
{
    public static class ApplicationContextMigrator
    {
        public static async Task MigrateAsync(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
                await applicationContext.Database.MigrateAsync();
            }
        }
    }
}