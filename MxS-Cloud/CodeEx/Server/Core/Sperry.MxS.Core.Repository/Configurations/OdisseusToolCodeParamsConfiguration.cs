using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Odisseus;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class OdisseusToolCodeParamsConfiguration : IEntityTypeConfiguration<OdisseusToolCodeParams>
    {
        public void Configure(EntityTypeBuilder<OdisseusToolCodeParams> builder)
        {
            builder.ToTable("OdisseusToolCodeParams");

            builder.Ignore(item => item.Well);
            builder.Ignore(item => item.State);
            builder.Ignore(item => item.TieinN);
            builder.Ignore(item => item.TieinE);
            builder.Ignore(item => item.TieinV);
            builder.Ignore(item => item.AccMis);
            builder.Ignore(item => item.AccSFE);
            builder.Ignore(item => item.GyroZB);
            builder.Ignore(item => item.GyroMis);
            builder.Ignore(item => item.GyroSFE);
            builder.Ignore(item => item.GyroZrN);
            builder.Ignore(item => item.TrueInc);
            builder.Ignore(item => item.AccZBias);
            builder.Ignore(item => item.GravityB);
            builder.Ignore(item => item.GyroXYB1);
            builder.Ignore(item => item.GyroXYB2);
            builder.Ignore(item => item.GyroXYrN);
            builder.Ignore(item => item.Misalign);
            builder.Ignore(item => item.RelDepth);
            builder.Ignore(item => item.ToolType);
            builder.Ignore(item => item.AccXYBias);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.GyroDrift);
            builder.Ignore(item => item.GyroError);
            builder.Ignore(item => item.ModelType);
            builder.Ignore(item => item.AzimuthRef);
            builder.Ignore(item => item.CompassRef);
            builder.Ignore(item => item.DStringMag);
            builder.Ignore(item => item.DepthUnits);
            builder.Ignore(item => item.GyroZGdep1);
            builder.Ignore(item => item.GyroZGdep2);
            builder.Ignore(item => item.StdIFRIIFR);
            builder.Ignore(item => item.ConeAzimuth);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.GyroCompass);
            builder.Ignore(item => item.GyroXYGdep1);
            builder.Ignore(item => item.GyroXYGdep2);
            builder.Ignore(item => item.GyroXYGdep3);
            builder.Ignore(item => item.GyroXYGdep4);
            builder.Ignore(item => item.ISCWSA_GYRO);
            builder.Ignore(item => item.MagneticMud);
            builder.Ignore(item => item.SurveyLegNo);
            builder.Ignore(item => item.BPTYPEERRORS);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.SAGCorrected);
            builder.Ignore(item => item.BiasSymmetric);
            builder.Ignore(item => item.ISCWSA_ERRORS);
            builder.Ignore(item => item.MassUnbalSpin);
            builder.Ignore(item => item.LastEditedTime);
            builder.Ignore(item => item.MassUnbalInput);
            builder.Ignore(item => item.ConeInclination);
            builder.Ignore(item => item.IsStartDepthValid);
            builder.Ignore(item => item.WOLFFdeWARDT_ERRORS);

            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.Property(item => item.ToolCodeName).HasMaxLength(500).IsRequired();

            builder.HasOne(toolcode => toolcode.OdisseusToolCode).WithMany(toolCodeParams => toolCodeParams.OdisseusToolCodeParameters).HasForeignKey(toolCodeParams => toolCodeParams.FileId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
