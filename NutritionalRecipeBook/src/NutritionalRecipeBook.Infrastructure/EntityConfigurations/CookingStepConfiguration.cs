using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class CookingStepConfiguration : BaseEntityConfiguration<CookingStep>
    {
        public override void Configure(EntityTypeBuilder<CookingStep> builder)
        {
            base.Configure(builder);

            builder.ToTable(TableNames.CookingStepTable);

            builder
                .HasOne<Recipe>()
                .WithMany(recipe => recipe.CookingSteps)
                .HasForeignKey(cookingStep => cookingStep.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .Property(cookingStep => cookingStep.Instruction)
                .HasMaxLength(ColumnConfigurationConstants.InstructionMaxLength)
                .IsRequired();
        }
    }
}