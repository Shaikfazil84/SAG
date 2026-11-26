using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Odisseus;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class WellConfiguration : IEntityTypeConfiguration<Well>
    {
        public void Configure(EntityTypeBuilder<Well> builder)
        {
            builder.ToTable("Well");

            builder.Ignore(well => well.State);
            builder.Ignore(well => well.Errors);
            builder.Ignore(well => well.MagDip);
            builder.Ignore(well => well.UnitSet);
            builder.Ignore(well => well.TimeOffset);
            builder.Ignore(well => well.FilterIndex);
            builder.Ignore(well => well.RunsFilters);
            builder.Ignore(well => well.SkipPreview);
            builder.Ignore(well => well.AllSolutions);
            builder.Ignore(well => well.StateChanged);
            builder.Ignore(well => well.AllRawSurveys);
            builder.Ignore(well => well.MergeRequired);
            builder.Ignore(well => well.Observatories);
            builder.Ignore(well => well.AllPlanSurveys);
            builder.Ignore(well => well.MappedAppUsers);
            builder.Ignore(well => well.AllShortSurveys);
            builder.Ignore(well => well.LastSurveyDepth);
            builder.Ignore(well => well.LastSurveyTaken);
            builder.Ignore(well => well.IsPendingReview);
            builder.Ignore(well => well.NewSurveysCount);
            builder.Ignore(well => well.TotalCorrection);
            builder.Ignore(well => well.IsDefinitiveOnly);
            builder.Ignore(well => well.MagFieldStrength);
            builder.Ignore(well => well.MagneticDipAngle);
            builder.Ignore(well => well.ProcessingStatus);
            builder.Ignore(well => well.IsRecentlyUpdated);
            builder.Ignore(well => well.SelectedRunFilter);
            builder.Ignore(well => well.AllCorrectedSurveys);
            builder.Ignore(well => well.MagneticDeclination);
            builder.Ignore(well => well.SinceLastSurveyTime);
            builder.Ignore(well => well.CartesianCordUnitSet);
            builder.Ignore(well => well.IsPinnnedInDashBoard);
            builder.Ignore(well => well.RigStaleNotification);
            builder.Ignore(well => well.MagneticFieldStrength);
            builder.Ignore(well => well.PendingRunNotification);
            builder.Ignore(well => well.SelectedSurveyCategory);
            builder.Ignore(well => well.AverageReturnTimeForWell);
            builder.Ignore(well => well.IsMFMIFR1ValidationFailed);
            builder.Ignore(well => well.SelectedRawSurveyCategory);
            builder.Ignore(well => well.MagneticValuesNeedsUpdating);
            builder.Ignore(well => well.SelectedLocalExportTemplate);
            builder.Ignore(well => well.SelectedLocalImportTemplate);
            builder.Ignore(well => well.WaitingObservatoryNotification);
            builder.Ignore(well => well.MFMIFR1ValidationFailedErrorMessage);

            builder.Property(well => well.Id).ValueGeneratedNever();

            builder.HasMany<Waypoint>(well => well.Waypoints);
            builder.HasMany<OdisseusToolCodeSection>(well => well.OdisseusToolCodeSections);
        }
    }
}
