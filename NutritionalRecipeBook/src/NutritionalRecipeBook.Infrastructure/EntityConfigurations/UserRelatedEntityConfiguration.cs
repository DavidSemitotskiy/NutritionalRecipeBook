using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class UserRelatedEntityConfiguration<TEntity> : BaseEntityConfiguration<TEntity>
        where TEntity : UserRelatedEntity
    {
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);

            builder
                .Property(comment => comment.UserId)
                .HasMaxLength(ColumnConfigurationConstants.UserIdMaxLength)
                .IsRequired();
        }
    }
}