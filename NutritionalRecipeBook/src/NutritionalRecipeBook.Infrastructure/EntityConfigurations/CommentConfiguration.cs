using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class CommentConfiguration : UserRelatedEntityConfiguration<Comment>
    {
        public override void Configure(EntityTypeBuilder<Comment> builder)
        {
            base.Configure(builder);

            builder.ToTable(TableNames.CommentTable);

            builder
                .HasOne<Recipe>()
                .WithMany(recipe => recipe.Comments)
                .HasForeignKey(comment => comment.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .Property(comment => comment.Content)
                .HasMaxLength(ColumnConfigurationConstants.ContentMaxLength)
                .IsRequired();
        }
    }
}