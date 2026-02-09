using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class UserFavouriteRecipeConfiguration : IEntityTypeConfiguration<UserFavouriteRecipe>
    {
        public void Configure(EntityTypeBuilder<UserFavouriteRecipe> builder)
        {
            builder.ToTable(TableNames.UserFavouriteRecipeTable);

            builder.HasKey(
                userFavouriteRecipe => 
                    new 
                    { 
                        userFavouriteRecipe.UserId,
                        userFavouriteRecipe.RecipeId
                    });

            builder
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(userFavouriteRecipe => userFavouriteRecipe.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne<Recipe>()
                .WithMany()
                .HasForeignKey(userFavouriteRecipe => userFavouriteRecipe.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}