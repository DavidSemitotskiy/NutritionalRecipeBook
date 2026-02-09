using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class ShoppingListConfiguration : UserRelatedEntityConfiguration<ShoppingList>
    {
        public override void Configure(EntityTypeBuilder<ShoppingList> builder)
        {
            base.Configure(builder);

            builder.ToTable(TableNames.ShoppingListTable);
        }
    }
}