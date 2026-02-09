using Microsoft.EntityFrameworkCore;
using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;

namespace NutritionalRecipeBook.IdentityServer.Utils
{
    public static class SeedConfiguration
    {
        public static async Task SeedAsync(WebApplication app)
        {
            using (var scope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var persistedGrantDbContext = scope.ServiceProvider.GetRequiredService<PersistedGrantDbContext>();
                await persistedGrantDbContext.Database.MigrateAsync();

                var configurationDbContext = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
                await configurationDbContext.Database.MigrateAsync();

                if (!(await configurationDbContext.IdentityResources.AnyAsync()))
                {
                    foreach (var identityResource in IdentityConfiguration.GetIdentityResources())
                    {
                        await configurationDbContext.IdentityResources.AddAsync(identityResource.ToEntity());
                    }

                    await configurationDbContext.SaveChangesAsync();
                }

                if (!(await configurationDbContext.ApiScopes.AnyAsync()))
                {
                    foreach (var resource in IdentityConfiguration.GetApiScopes())
                    {
                        await configurationDbContext.ApiScopes.AddAsync(resource.ToEntity());
                    }

                    await configurationDbContext.SaveChangesAsync();
                }

                if (!(await configurationDbContext.Clients.AnyAsync()))
                {
                    foreach (var client in IdentityConfiguration.GetClients(app.Configuration))
                    {
                        await configurationDbContext.Clients.AddAsync(client.ToEntity());
                    }

                    await configurationDbContext.SaveChangesAsync();
                }
            }
        }
    }
}