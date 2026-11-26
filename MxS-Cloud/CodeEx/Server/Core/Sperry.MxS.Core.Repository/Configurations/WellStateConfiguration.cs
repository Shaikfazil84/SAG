using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.UserState;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class WellStateConfiguration : IEntityTypeConfiguration<WellState>
    {
        public void Configure(EntityTypeBuilder<WellState> builder)
        {
            builder.ToTable("WellState");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.UserStateId)
                .IsRequired();

            builder.Property(e => e.WellId)
                .IsRequired();

            builder.Property(e => e.StateJson)
                .HasColumnType("NVARCHAR(MAX)");

            builder.Property(e => e.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(e => e.LastUpdated)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            // Foreign Key to UserState with CASCADE delete
            builder.HasOne(e => e.UserState)
                .WithMany()
                .HasForeignKey(e => e.UserStateId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WellState_UserState");

            // Unique constraint on UserStateId + WellId
            builder.HasIndex(e => new { e.UserStateId, e.WellId })
                .IsUnique()
                .HasDatabaseName("UQ_WellState_UserWell");

            // Index on UserStateId for FK queries
            builder.HasIndex(e => e.UserStateId)
                .HasDatabaseName("IX_WellState_UserStateId");

            // Index on WellId for well-specific queries
            builder.HasIndex(e => e.WellId)
                .HasDatabaseName("IX_WellState_WellId");
        }
    }
}
