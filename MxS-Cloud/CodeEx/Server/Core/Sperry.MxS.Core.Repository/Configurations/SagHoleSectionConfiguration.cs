using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Sag;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class SagHoleSectionConfiguration : IEntityTypeConfiguration<SagHoleSection>
    {
        public void Configure(EntityTypeBuilder<SagHoleSection> builder)
        {
            builder.ToTable("SagHoleSection");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.SagInputId)
                .IsRequired();

            builder.HasIndex(e => e.SagInputId)
                .HasDatabaseName("IX_SagHoleSection_SagInputId");
        }
    }
}
