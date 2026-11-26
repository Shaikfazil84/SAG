using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Halliburton.Core.Units;
using Halliburton.Core.Units.Interfaces;
using Halliburton.User.Units;
using Halliburton.User.Units.Interfaces;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SDS.SurveyQC.AdiServices;
using SDS.SurveyQC.Common.Constants;
using SDS.SurveyQC.Common.Helpers;
using SDS.SurveyQC.Common.Interfaces;
using SDS.SurveyQC.Common.Models.Configuration;
using SDS.SurveyQC.Common.Services;
using SDS.SurveyQC.DataProvider.Domain.Configuration;
using SDS.SurveyQC.DataProvider.Domain.Helpers;
using SDS.SurveyQC.DataProvider.Hubs;
using SDS.SurveyQC.DataProvider.Interfaces;
using SDS.SurveyQC.DataProvider.Services;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.IO.Compression;

namespace SDS.SurveyQC.DataProvider;

/// <summary>
/// Application startup configuration
/// </summary>
public class Startup
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="Startup"/> class
    /// </summary>
    /// <param name="configuration">The configuration instance</param>
    /// <param name="environment">The web host environment</param>
    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    /// <summary>
    /// Configure services
    /// </summary>
    public void ConfigureServices(IServiceCollection services)
    {
        var configuration = _configuration.Get<ApplicationConfiguration>();
        if (configuration != null)
        {
            services.AddSingleton(configuration);
        }


        // Add controllers
        services.AddControllers(options =>
        {
            options.Conventions.Add(new Microsoft.AspNetCore.Mvc.ApplicationModels.RouteTokenTransformerConvention(
                new SlugifyParameterTransformer()));
        });

        // Add SignalR with compression
        var enableSignalRCompression = _configuration.GetValue<bool>("SignalR:EnableCompression", true);
        var compressionLevelStr = _configuration.GetValue<string>("SignalR:CompressionLevel", "Fastest");
        CompressionLevel compressionLevel = compressionLevelStr switch
        {
            "Optimal" => CompressionLevel.Optimal,
            "Fastest" => CompressionLevel.Fastest,
            "NoCompression" => CompressionLevel.NoCompression,
            "SmallestSize" => CompressionLevel.SmallestSize,
            _ => CompressionLevel.Fastest
        };

        services.AddSignalR(options =>
        {
            // Enable compression for all SignalR messages
            options.EnableDetailedErrors = _environment.IsDevelopment();
        })
        .AddJsonProtocol(options =>
        {
            // Configure JSON serialization options if needed
            options.PayloadSerializerOptions.PropertyNameCaseInsensitive = true;
        });
        
        // Configure response compression for SignalR
        if (enableSignalRCompression)
        {
            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<GzipCompressionProvider>();
                options.MimeTypes = new[]
                {
                    "application/json",
                    "application/octet-stream",
                    "text/plain"
                };
            });
            
            services.Configure<GzipCompressionProviderOptions>(options =>
            {
                options.Level = compressionLevel;
            });
        }

        // Register ADI services
        ConfigureAdiServices(services);

        ConfigureApiVersioning(services);
        ConfigureOpenTelemetry(services);
        ConfigureSwagger(services);
        ConfigureHealth(services);
        ConfigureCors(services);
    }

    /// <summary>
    /// Configure application pipeline
    /// </summary>
    public void Configure(WebApplication app)
    {
        // Health checks (early in pipeline)
        app.MapHealthChecks(ApiRoutes.Health.Healthz);
        app.MapHealthChecks(ApiRoutes.Health.Readyz);

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler(ApiRoutes.Error.Handler);
            app.UseHsts();
        }

        // Configure Swagger
        ConfigureSwaggerUI(app);

        app.UseHttpsRedirection();
        
        // Enable response compression (if configured)
        if (_configuration.GetValue<bool>("SignalR:EnableCompression", true))
        {
            app.UseResponseCompression();
        }
        
        // Header logging middleware
        app.UseMiddleware<HeaderLoggingMiddleware>();

        app.UseRouting();

        app.UseCors("AllowAll");

        app.MapControllers();
        app.MapHub<SurveyQCHub>("/surveyQCHub");
    }

    private void ConfigureApiVersioning(IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(
                Versions.CurrentVersion.Major, 
                Versions.CurrentVersion.Minor);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
            options.ApiVersionReader = ApiVersionReader.Combine(
                new UrlSegmentApiVersionReader(),
                new HeaderApiVersionReader("x-api-version"),
                new MediaTypeApiVersionReader("v"));
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });
    }

    private void ConfigureOpenTelemetry(IServiceCollection services)
    {
        var serviceName = _configuration.GetValue<string>("OpenTelemetry:ServiceName") ?? "SurveyQC-DataProvider";
        var endpoint = _configuration.GetValue<string>("OpenTelemetry:Endpoint");
        var enableTracing = _configuration.GetValue<bool>("OpenTelemetry:EnableTracing", true);
        var enableMetrics = _configuration.GetValue<bool>("OpenTelemetry:EnableMetrics", true);

        var resourceBuilder = ResourceBuilder.CreateDefault().AddService(
            serviceName: serviceName,
            serviceVersion: typeof(Program).Assembly.GetName().Version?.ToString() ?? "unknown",
            serviceInstanceId: Environment.MachineName);

        var openTelemetryBuilder = services.AddOpenTelemetry();

        if (enableTracing)
        {
            openTelemetryBuilder.WithTracing(builder =>
            {
                builder
                    .SetResourceBuilder(resourceBuilder)
                    .AddSource(serviceName)
                    .AddHttpClientInstrumentation()
                    .AddAspNetCoreInstrumentation();

                if (!string.IsNullOrEmpty(endpoint))
                {
                    builder.AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(endpoint);
                    });
                }
                else
                {
                    builder.AddConsoleExporter();
                }
            });
        }

        if (enableMetrics)
        {
            openTelemetryBuilder.WithMetrics(builder =>
            {
                builder
                    .SetResourceBuilder(resourceBuilder)
                    .AddHttpClientInstrumentation()
                    .AddAspNetCoreInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddProcessInstrumentation();

                if (!string.IsNullOrEmpty(endpoint))
                {
                    builder.AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(endpoint);
                    });
                }
                else
                {
                    builder.AddConsoleExporter();
                }
            });
        }
    }

    private void ConfigureSwagger(IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        
        // Add a transient configuration for Swagger that will be resolved at runtime
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
        
        services.AddSwaggerGen(options =>
        {
            // Add security definitions
            var securityDefs = _configuration.GetSection("Swagger:SecurityDefinitions")
                .Get<List<SwaggerSecurityDefinitionConfig>>() ?? [];

            foreach (var securityDef in securityDefs)
            {
                if (securityDef.Type == "Http")
                {
                    options.AddSecurityDefinition(securityDef.Id, new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = securityDef.Scheme,
                        BearerFormat = securityDef.BearerFormat,
                        Name = securityDef.Name,
                        In = ParameterLocation.Header,
                        Description = securityDef.Description
                    });
                }
                else if (securityDef.Type == "ApiKey")
                {
                    options.AddSecurityDefinition(securityDef.Id, new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.ApiKey,
                        Name = securityDef.Name,
                        In = ParameterLocation.Header,
                        Description = securityDef.Description
                    });
                }
            }

            // Include XML comments
            var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // Add path prefix filter
            options.DocumentFilter<PathPrefixInsertDocumentFilter>();
        });
    }

    private void ConfigureSwaggerUI(WebApplication app)
    {
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            // Generate Swagger endpoint for each API version
            foreach (var description in provider.ApiVersionDescriptions.Reverse())
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    description.GroupName.ToUpperInvariant());
            }

            options.RoutePrefix = ApiRoutes.Swagger.RoutePrefix; // Serve Swagger UI at /swagger
        });
    }

    private void ConfigureHealth(IServiceCollection services)
    {
        services.AddHealthChecks();
    }

    private void ConfigureCors(IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });
    }

    private void ConfigureAdiServices(IServiceCollection services)
    {
        services.AddTransient<IDataProvider, AdiDataProvider>();
        services.AddTransient<IRealtimeMonitor, AdiRealtimeMonitor>();
        services.AddSingleton<IJobManager, JobManager>();
        services.AddSingleton<IServerCommunicator, ServerCommunicator>();
        services.AddSingleton<IUnitManager, UnitManager>();
        services.AddSingleton<IUserUnitsManager, UserUnitsManager>();
    }
}
