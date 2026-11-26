using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.UserState;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class UserStateConfiguration : IEntityTypeConfiguration<UserState>
    {
        public void Configure(EntityTypeBuilder<UserState> builder)
        {
            builder.ToTable("UserState");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(e => e.StateJson)
                .HasColumnType("NVARCHAR(MAX)");

            builder.Property(e => e.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(e => e.LastUpdated)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            // Unique constraint on Email
            builder.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("UQ_UserState_Email");

            // Index on LastUpdated for cleanup queries
            builder.HasIndex(e => e.LastUpdated)
                .HasDatabaseName("IX_UserState_LastUpdated");
        }
    }
}
