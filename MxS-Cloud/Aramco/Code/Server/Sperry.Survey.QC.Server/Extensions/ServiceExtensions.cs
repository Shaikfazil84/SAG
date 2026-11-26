using Halliburton.Core.Units;
using Halliburton.Core.Units.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.VisualBasic;
using Sperry.MxS.Core.Common.Models;
using Sperry.Survey.QC.Common;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Services;
using Sperry.Survey.QC.Repository;
using Sperry.Survey.QC.Services;
using Microsoft.Data.SqlClient;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Sperry.Survey.QC.Server.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            services.Configure<DatabaseConnectionInfo>(configurationManager.GetSection("Database"));
            services.AddSingleton(resolver =>
            {
                var options = resolver.GetRequiredService<IOptions<DatabaseConnectionInfo>>().Value;
                options.IsSimulation = Program.IsSimulation;
                if (!string.IsNullOrEmpty(options.ConnectionString))
                {
                    var builder = new SqlConnectionStringBuilder(options.ConnectionString);
                    var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
                    if (!string.IsNullOrEmpty(dbPassword))
                        builder.Password = dbPassword;
                    options.ConnectionString = builder.ConnectionString;
                }
                return options;
            });

            services.Configure<MxSServerInfo>(configurationManager.GetSection("MxSServerInfo"));
            services.TryAddSingleton(sp => sp.GetRequiredService<IOptions<MxSServerInfo>>().Value);

            ApplicationConfiguration configuration = configurationManager.Get<ApplicationConfiguration>();
            if (!string.IsNullOrEmpty(configuration.ConnectionString))
            {
                var connBuilder = new SqlConnectionStringBuilder(configuration.ConnectionString);
                var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
                if (!string.IsNullOrEmpty(dbPassword))
                    connBuilder.Password = dbPassword;
                configuration.ConnectionString = connBuilder.ConnectionString;
            }
            services.AddProblemDetails();
            services.AddCors(options =>
            {
                options.AddPolicy(SurveyQCConstants.CorsPolicyName, builder =>
                   builder.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials());
            });
            services.AddSingleton(configuration);
            services.AddControllers();
            services.AddProblemDetails();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddSingleton<ISurveyQCStateManager, SurveyQCStateManager>();
            services.AddTransient<ISurveyCalculations, SurveyCalculations>();
            services.AddTransient<IUnitManager, UnitManager>();
            services.AddTransient<IRawAxisResolverService, RawAxisResolverService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<IWellboreRepository, WellboreRepository>();
            services.AddTransient<IWitsmlService, WitsmlService>();
            services.AddTransient<IWitsmlRepository, WitsmlRepository>();
            services.AddTransient<IWellboreConversionService, WellboreConversionService>();
            services.AddSingleton<ISurveyQCProcessor, SurveyQCProcessor>();
            services.AddSingleton<IClientRealtimeService, ClientRealtimeService>();
            services.AddTransient<ISurveyQCHealthService, SurveyQCHealthService>();
            services.AddTransient<IServerCommunicator, ServerCommunicator>();
            services.AddTransient<IWellUpdateHandlerService, WellUpdateHandlerService>();
            services.AddSignalR();

            return services;
        }
    }
}
