using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class RatingConfiguration : BaseEntityConfiguration<Rating>
    {
        public override void Configure(EntityTypeBuilder<Rating> builder)
        {
            base.Configure(builder);

            builder.ToTable(TableNames.RatingTable);

            builder
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(rating => rating.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne<Recipe>()
                .WithMany(recipe => recipe.Ratings)
                .HasForeignKey(rating => rating.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .Property(rating => rating.Score)
                .HasMaxLength(ColumnConfigurationConstants.ScoreMaxLength);
        }
    }
}