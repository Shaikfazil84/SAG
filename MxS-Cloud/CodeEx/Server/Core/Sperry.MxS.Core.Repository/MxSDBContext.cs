using Microsoft.EntityFrameworkCore;
using Sperry.MxS.Core.Repository.Configurations;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Models.Odisseus;
using DocumentFormat.OpenXml.InkML;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Models.UserState;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Sag;
using Sperry.MxS.Core.Common.Models.Webhook;
namespace Sperry.MxS.Core.Repository
{
    public class MxSDBContext : DbContext
    {
        private MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;

        public MxSDBContext(MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
            base.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        public virtual DbSet<AdminUser> AdminUser { get; set; } = null!;
        
        public virtual DbSet<MxSAuthUser> MxSAuthUser { get; set; } = null!;
        
        public virtual DbSet<ApiServerSettings> ApiServerSettings { get; set; } = null!;
        
        public virtual DbSet<AppUser> AppUser { get; set; } = null!;
        
        public virtual DbSet<ASAGlobalPreConditionRule> ASAGlobalPreConditionRule { get; set; } = null!;
        
        public virtual DbSet<ASAGlobalRule> ASAGlobalRule { get; set; } = null!;
        
        public virtual DbSet<BGSWaypoint> BGSWaypoint { get; set; } = null!;
        
        public virtual DbSet<BGSWaypointsSummary> BGSWaypointsSummary { get; set; } = null!;
        
        public virtual DbSet<BGSDataPoint> BgsDataPoint { get; set; } = null!;
        
        public virtual DbSet<BGSWebsiteInfo> BgsWebsiteInfo { get; set; } = null!;
        
        public virtual DbSet<CorrectedSurvey> CorrectedSurvey { get; set; } = null!;

        public virtual DbSet<CorrectedSurveyValues> CorrectedSurveyValues { get; set; } = null!;

        public virtual DbSet<CustomerImages> CustomerImage { get; set; } = null!;
        
        public virtual DbSet<CustomerReportData> CustomerReportData { get; set; } = null!;
        
        public virtual DbSet<CustomerReport> CustomerReport { get; set; } = null!;
        
        public virtual DbSet<CustomerReportTemplate> CustomerReportTemplate { get; set; } = null!;
        
        public virtual DbSet<CustomerReportTemplateData> CustomerReportTemplateData { get; set; } = null!;
        
        public virtual DbSet<ExportImportTemplateInformation> ExportImportTemplateInformation { get; set; } = null!;
        
        public virtual DbSet<HypercubeWebsiteInfo> HypercubeWebsiteInfo { get; set; } = null!;
        
        public virtual DbSet<MagneticModel> MagneticModel { get; set; } = null!;

        public virtual DbSet<MaxSurveyActionResult> MaxSurveyActionResult { get; set; } = null!;
        
        public virtual DbSet<MaxSurveyPreConditionRule> MaxSurveyPreConditionRule { get; set; } = null!;
        
        public virtual DbSet<MaxSurveyRule> MaxSurveyRule { get; set; } = null!;
        
        public virtual DbSet<MaxSurveyRuleResponse> MaxSurveyRuleResponse { get; set; } = null!;
        
        public virtual DbSet<MaxSurveyRuleSetResponse> MaxSurveyRuleSetResponse { get; set; } = null!;
        
        public virtual DbSet<ObservatoryReading> ObservatoryReading { get; set; } = null!;
        
        public virtual DbSet<ObservatoryStation> ObservatoryStation { get; set; } = null!;
        
        public virtual DbSet<OdisseusToolCode> OdisseusToolCode { get; set; } = null!;
        
        public virtual DbSet<OdisseusToolCodeData> OdisseusToolCodeData { get; set; } = null!;
        
        public virtual DbSet<OdisseusToolCodeParams> OdisseusToolCodeParams { get; set; } = null!;
        
        public virtual DbSet<OdisseusToolCodeSection> OdisseusToolCodeSection { get; set; } = null!;
        
        public virtual DbSet<PlanSurvey> PlanSurvey { get; set; } = null!;
        
        public virtual DbSet<RawSurvey> Rawsurvey { get; set; } = null!;
        
        public virtual DbSet<ResourceGroup> ResourceGroup { get; set; } = null!;
        
        public virtual DbSet<Run> Run { get; set; } = null!;
        
        public virtual DbSet<ShortSurvey> ShortSurvey { get; set; } = null!;
        
        public virtual DbSet<Solution> Solution { get; set; } = null!;
        
        public virtual DbSet<Uncertainty> Uncertainty { get; set; } = null!;
        
        public virtual DbSet<Waypoint> Waypoint { get; set; } = null!;

        public virtual DbSet<WaitObservatoryCorrectedSurvey> WaitObservatoryCorrectedSurvey { get; set; } = null!;

        public virtual DbSet<Well> Well { get; set; } = null!;

        public virtual DbSet<WellBackup> WellBackup { get; set; } = null!;

        public virtual DbSet<WellDetailsBackup> WellDetailsBackup { get; set; } = null!;

        public virtual DbSet<UserState> UserState { get; set; } = null!;

        public virtual DbSet<WellState> WellState { get; set; } = null!;

        public virtual DbSet<IfsSession> IfsSession { get; set; } = null!;

        public virtual DbSet<IfsInput> IfsInput { get; set; } = null!;

        public virtual DbSet<IfsFinalSurvey> IfsFinalSurvey { get; set; } = null!;

        public virtual DbSet<IfsMwdSurvey> IfsMwdSurvey { get; set; } = null!;

        public virtual DbSet<IfsCalcFilteredCi> IfsCalcFilteredCi { get; set; } = null!;

        public virtual DbSet<IfsCalcSmoothedCi> IfsCalcSmoothedCi { get; set; } = null!;

        public virtual DbSet<IfsCalcInterpolatedMwd> IfsCalcInterpolatedMwd { get; set; } = null!;

        public virtual DbSet<IfsCalcTiedInc> IfsCalcTiedInc { get; set; } = null!;

        public virtual DbSet<SagInput> SagInput { get; set; } = null!;

        public virtual DbSet<SagComponent> SagComponent { get; set; } = null!;

        public virtual DbSet<SagHoleSection> SagHoleSection { get; set; } = null!;

        public virtual DbSet<WebhookProvider> WebhookProvider { get; set; } = null!;

        public virtual DbSet<WebhookWellMapping> WebhookWellMapping { get; set; } = null!;

        public virtual DbSet<WebhookEvent> WebhookEvent { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (!string.IsNullOrEmpty(_mxSDatabaseConnectionInfo.ConnectionString))
                {
                    ConfigureSqlServer(optionsBuilder, _mxSDatabaseConnectionInfo.ConnectionString);
                }
                else
                {
                    ConfigureSqlExpress(optionsBuilder);
                }
            }
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new AppUserConfiguration());
            modelBuilder.ApplyConfiguration(new AdminUserConfiguration());
            modelBuilder.ApplyConfiguration(new MxSAuthUserConfiguration());
            modelBuilder.ApplyConfiguration(new ApiServerSettingsConfiguration());
            modelBuilder.ApplyConfiguration(new ASAGlobalPreConditionRuleConfiguration());
            modelBuilder.ApplyConfiguration(new ASAGlobalRuleConfiguration());
            modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
            modelBuilder.ApplyConfiguration(new BgsDataPointConfiguration());
            modelBuilder.ApplyConfiguration(new BGSWaypointConfiguration());
            modelBuilder.ApplyConfiguration(new BGSWaypointsSummaryConfiguration());
            modelBuilder.ApplyConfiguration(new BgsWebsiteInfoConfiguration());
            modelBuilder.ApplyConfiguration(new CorrectedSurveyConfiguration());
            modelBuilder.ApplyConfiguration(new CorrectedSurveyValuesConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerReportConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerReportTemplateConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerReportDataConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerReportTemplateDataConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerImagesConfiguration());
            modelBuilder.ApplyConfiguration(new ExportImportTemplateInformationConfiguration());
            modelBuilder.ApplyConfiguration(new HypercubeWebsiteInfoConfiguration());
            //modelBuilder.ApplyConfiguration(new ImportSurveyResultConfiguration());
            modelBuilder.ApplyConfiguration(new MaxSurveyActionResultConfiguration());
            modelBuilder.ApplyConfiguration(new MaxSurveyPreConditionRuleConfiguration());
            modelBuilder.ApplyConfiguration(new MaxSurveyRuleConfiguration());
            modelBuilder.ApplyConfiguration(new MaxSurveyRuleResponseConfiguration());
            modelBuilder.ApplyConfiguration(new MaxSurveyRuleSetResponseConfiguration());
            modelBuilder.ApplyConfiguration(new ObservatoryReadingConfiguration());
            modelBuilder.ApplyConfiguration(new ObservatoryStationConfiguration());
            modelBuilder.ApplyConfiguration(new OdisseusToolCodeConfiguration());
            modelBuilder.ApplyConfiguration(new OdisseusToolCodeDataConfiguration());
            modelBuilder.ApplyConfiguration(new OdisseusToolCodeParamsConfiguration());
            modelBuilder.ApplyConfiguration(new OdisseusToolCodeSectionConfiguration());
            modelBuilder.ApplyConfiguration(new PlanSurveyConfiguration());
            modelBuilder.ApplyConfiguration(new RawSurveyConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceGroupConfiguration());
            modelBuilder.ApplyConfiguration(new ResultSurveyValueConfiguration());
            modelBuilder.ApplyConfiguration(new RunConfiguration());
            modelBuilder.ApplyConfiguration(new ShortSurveyConfiguration());
            modelBuilder.ApplyConfiguration(new SolutionConfiguration());
            modelBuilder.ApplyConfiguration(new UncertaintyConfiguration());
            modelBuilder.ApplyConfiguration(new WellConfiguration());
            modelBuilder.ApplyConfiguration(new WaypointConfiguration());
            modelBuilder.ApplyConfiguration(new WellBackupConfiguration());
            modelBuilder.ApplyConfiguration(new WellBackupDetailsConfiguration());
            modelBuilder.ApplyConfiguration(new UserStateConfiguration());
            modelBuilder.ApplyConfiguration(new WellStateConfiguration());
            modelBuilder.ApplyConfiguration(new IfsSessionConfiguration());
            modelBuilder.ApplyConfiguration(new IfsInputConfiguration());
            modelBuilder.ApplyConfiguration(new IfsFinalSurveyConfiguration());
            modelBuilder.ApplyConfiguration(new IfsMwdSurveyConfiguration());
            modelBuilder.ApplyConfiguration(new IfsCalcFilteredCiConfiguration());
            modelBuilder.ApplyConfiguration(new IfsCalcSmoothedCiConfiguration());
            modelBuilder.ApplyConfiguration(new IfsCalcInterpolatedMwdConfiguration());
            modelBuilder.ApplyConfiguration(new IfsCalcTiedIncConfiguration());
            modelBuilder.ApplyConfiguration(new SagInputConfiguration());
            modelBuilder.ApplyConfiguration(new SagComponentConfiguration());
            modelBuilder.ApplyConfiguration(new SagHoleSectionConfiguration());
            modelBuilder.ApplyConfiguration(new WebhookProviderConfiguration());
            modelBuilder.ApplyConfiguration(new WebhookWellMappingConfiguration());
            modelBuilder.ApplyConfiguration(new WebhookEventConfiguration());
        }

        private void ConfigureSqlServer(DbContextOptionsBuilder optionsBuilder, string connectionString)
        {
            optionsBuilder.UseSqlServer(connectionString, query => query.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
        }

        private void ConfigureSqlExpress(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_mxSDatabaseConnectionInfo.DatabasePath, query => query.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
        }
    }
}