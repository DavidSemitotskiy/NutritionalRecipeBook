using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class ShoppingListIngredientConfiguration : BaseEntityConfiguration<ShoppingListIngredient>
    {
        public override void Configure(EntityTypeBuilder<ShoppingListIngredient> builder)
        {
            base.Configure(builder);

            builder.ToTable(TableNames.ShoppingListIngredientTable);

            builder
                .HasOne<ShoppingList>()
                .WithMany(shoppingList => shoppingList.ShoppingListIngredients)
                .HasForeignKey(shoppingListIngredient => shoppingListIngredient.ShoppingListId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .Property(shoppingList => shoppingList.IngredientName)
                .HasMaxLength(ColumnConfigurationConstants.IngredientNameMaxLength)
                .IsRequired();
        }
    }
}