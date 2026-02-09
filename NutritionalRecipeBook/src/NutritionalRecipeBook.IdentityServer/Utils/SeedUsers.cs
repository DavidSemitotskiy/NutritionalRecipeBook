using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using IdentityModel;
using NutritionalRecipeBook.IdentityServer.Data;
using NutritionalRecipeBook.IdentityServer.Models;

namespace NutritionalRecipeBook.IdentityServer.Utils
{
    public class SeedUsers
    {
        public static async Task SeedAsync(WebApplication app)
        {
            using (var scope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                
                await context.Database.MigrateAsync();
                
                var alice = await userManager.FindByNameAsync("alice");

                if (alice == null)
                {
                    alice = new ApplicationUser
                    {
                        Id = new Guid("67C86836-6BB3-4604-ED6A-08DD353DCDD4"),
                        UserName = "alice",
                        Email = "AliceSmith@email.com",
                        EmailConfirmed = true,
                    };

                    var result = await userManager.CreateAsync(alice, "Pass123$");
                    result = await userManager.AddClaimsAsync(alice, new Claim[]
                    {
                        new Claim(JwtClaimTypes.Name, "Alice Smith"),
                        new Claim(JwtClaimTypes.GivenName, "Alice"),
                        new Claim(JwtClaimTypes.FamilyName, "Smith"),
                        new Claim(JwtClaimTypes.WebSite, "http://alice.com"),
                    });
                }

                var bob = await userManager.FindByNameAsync("bob");

                if (bob == null)
                {
                    bob = new ApplicationUser
                    {
                        Id = new Guid("C909209D-130D-4D58-ED6B-08DD353DCDD4"),
                        UserName = "bob",
                        Email = "BobSmith@email.com",
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(bob, "Pass123$");
                    result = await userManager.AddClaimsAsync(bob, new Claim[]
                    {
                        new Claim(JwtClaimTypes.Name, "Bob Smith"),
                        new Claim(JwtClaimTypes.GivenName, "Bob"),
                        new Claim(JwtClaimTypes.FamilyName, "Smith"),
                        new Claim(JwtClaimTypes.WebSite, "http://bob.com"),
                        new Claim("location", "somewhere")
                    });
                }
            }
        }
    }
}