using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Extensions;

namespace NutritionalRecipeBook.Infrastructure.Services
{
    public class ApplicationContext : IdentityUserContext<User, int>
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<CookingStep> CookingSteps { get; set; }

        public DbSet<Rating> Ratings { get; set; }

        public DbSet<Recipe> Recipes { get; set; }

        public DbSet<RecipeIngredient> RecipeIngredients { get; set; }

        public DbSet<ShoppingList> ShoppingLists { get; set; }

        public DbSet<ShoppingListIngredient> ShoppingListIngredients { get; set; }

        public DbSet<UserFavouriteRecipe> UserFavouriteRecipes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);

            modelBuilder
                .Ignore<IdentityUserLogin<int>>()
                .Ignore<IdentityUserToken<int>>();

            modelBuilder.Seed();
        }
    }
}