using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class RecipeConfiguration : BaseEntityConfiguration<Recipe>
    {
        public override void Configure(EntityTypeBuilder<Recipe> builder)
        {
            base.Configure(builder);

            builder.ToTable(TableNames.RecipeTable);

            builder
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(recipe => recipe.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .Property(recipe => recipe.RecipeName)
                .HasMaxLength(ColumnConfigurationConstants.RecipeNameMaxLength)
                .IsRequired();

            builder
                .Property(recipe => recipe.Description)
                .HasMaxLength(ColumnConfigurationConstants.DescriptionMaxLength)
                .IsRequired(false);

            builder
                .Property(recipe => recipe.Category)
                .HasMaxLength(ColumnConfigurationConstants.CategoryMaxLength)
                .IsRequired(false);

            builder
                .Property(recipe => recipe.Preparation)
                .HasMaxLength(ColumnConfigurationConstants.PreparationMaxLength)
                .IsRequired(false);

            builder
                .Property(recipe => recipe.PhotoName)
                .HasMaxLength(ColumnConfigurationConstants.PhotoNameMaxLength)
                .IsRequired(false);

            builder
               .Property(recipe => recipe.PhotoFileName)
               .IsRequired(false);

            builder
                .Property(recipe => recipe.VideoTutorialName)
                .HasMaxLength(ColumnConfigurationConstants.VideoTutorialNameMaxLength)
                .IsRequired(false);

            builder
               .Property(recipe => recipe.VideoTutorialFileName)
               .IsRequired(false);
        }
    }
}