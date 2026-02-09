using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class RecipeIngredientConfiguration : BaseEntityConfiguration<RecipeIngredient>
    {
        public override void Configure(EntityTypeBuilder<RecipeIngredient> builder)
        {
            base.Configure(builder);

            builder.ToTable(TableNames.RecipeIngredientTable);

            builder
                .HasOne<Recipe>()
                .WithMany(recipe => recipe.RecipeIngredients)
                .HasForeignKey(recipeIngredient => recipeIngredient.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .Property(recipeIngredient => recipeIngredient.IngredientName)
                .HasMaxLength(ColumnConfigurationConstants.IngredientNameMaxLength)
                .IsRequired();
        }
    }
}