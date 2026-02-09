using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class ShoppingListConfiguration : BaseEntityConfiguration<ShoppingList>
    {
        public override void Configure(EntityTypeBuilder<ShoppingList> builder)
        {
            base.Configure(builder);

            builder.ToTable(TableNames.ShoppingListTable);

            builder
                .HasOne<User>()
                .WithOne()
                .HasForeignKey<ShoppingList>(shoppingList => shoppingList.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}