using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.EntityConfigurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable(TableNames.UserTable);

            builder
                .Ignore(user => user.AccessFailedCount)
                .Ignore(user => user.ConcurrencyStamp)
                .Ignore(user => user.LockoutEnabled)
                .Ignore(user => user.LockoutEnd)
                .Ignore(user => user.PhoneNumber)
                .Ignore(user => user.PhoneNumberConfirmed)
                .Ignore(user => user.TwoFactorEnabled);

            builder.Property(user => user.UserName).IsRequired();
            builder.Property(user => user.Email).IsRequired();
            builder.Property(user => user.PasswordHash).IsRequired();
            builder.Property(user => user.NormalizedEmail).IsRequired();
            builder.Property(user => user.NormalizedUserName).IsRequired();
            builder.Property(user => user.EmailConfirmed).HasColumnName(ColumnNames.IsEmailConfirmedColumn);

            builder
                .Property(user => user.FirstName)
                .HasMaxLength(ColumnConfigurationConstants.FirstNameMaxLength)
                .IsRequired();

            builder
                .Property(user => user.LastName)
                .HasMaxLength(ColumnConfigurationConstants.LastNameMaxLength)
                .IsRequired();
        }
    }
}