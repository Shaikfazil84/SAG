using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Sag;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class SagComponentConfiguration : IEntityTypeConfiguration<SagComponent>
    {
        public void Configure(EntityTypeBuilder<SagComponent> builder)
        {
            builder.ToTable("SagComponent");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.SagInputId)
                .IsRequired();

            builder.Property(e => e.Kind)
                .HasMaxLength(64);

            builder.Property(e => e.Material)
                .HasMaxLength(64);

            builder.Property(e => e.StabilizerType)
                .HasMaxLength(64);

            builder.HasIndex(e => e.SagInputId)
                .HasDatabaseName("IX_SagComponent_SagInputId");
        }
    }
}
