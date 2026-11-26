using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SDS.SurveyQC.Processor.Common.Interfaces;
using SDS.SurveyQC.Processor.Common.Models;
using SDS.SurveyQC.Processor.Domain.Configuration;
using SDS.SurveyQC.Processor.Domain.Helpers;
using SDS.SurveyQC.Processor.Services;
using SDS.SurveyQC.Processor.Services.Agents;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SDS.SurveyQC.Processor;

/// <summary>
/// Application startup configuration for the SurveyQC Processor.
/// </summary>
public class Startup
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="Startup"/> class.
    /// </summary>
    /// <param name="configuration">The configuration instance.</param>
    /// <param name="environment">The web host environment.</param>
    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    /// <summary>
    /// Configures services for the application.
    /// </summary>
    /// <param name="services">The service collection.</param>
    public void ConfigureServices(IServiceCollection services)
    {
        // Bind configuration
        var qcRulesConfig = _configuration.GetSection("QCRules").Get<QCRulesConfiguration>() ?? new QCRulesConfiguration();
        services.AddSingleton(qcRulesConfig);

        // Add controllers
        services.AddControllers(options =>
        {
            options.Conventions.Add(new Microsoft.AspNetCore.Mvc.ApplicationModels.RouteTokenTransformerConvention(
                new SlugifyParameterTransformer()));
        });

        // Register Agent services
        ConfigureAgentServices(services);

        // Configure API versioning
        ConfigureApiVersioning(services);

        // Configure OpenTelemetry
        ConfigureOpenTelemetry(services);

        // Configure Swagger
        ConfigureSwagger(services);

        // Configure Health checks
        ConfigureHealth(services);

        // Configure CORS
        ConfigureCors(services);
    }

    /// <summary>
    /// Configures the application pipeline.
    /// </summary>
    /// <param name="app">The web application.</param>
    public void Configure(WebApplication app)
    {
        // Health checks (early in pipeline)
        app.MapHealthChecks("/healthz");
        app.MapHealthChecks("/readyz");

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/error");
            app.UseHsts();
        }

        // Configure Swagger
        ConfigureSwaggerUI(app);

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors("AllowAll");
        app.MapControllers();
    }

    private void ConfigureAgentServices(IServiceCollection services)
    {
        // Register individual QC rule agents
        services.AddScoped<IQCRuleAgent, DoglegSeverityAgent>();
        services.AddScoped<IQCRuleAgent, BuildRateAgent>();
        services.AddScoped<IQCRuleAgent, WalkRateAgent>();
        services.AddScoped<IQCRuleAgent, GravityFieldAgent>();
        services.AddScoped<IQCRuleAgent, InclinationAgent>();
        services.AddScoped<IQCRuleAgent, AzimuthAgent>();

        // Register the agent orchestrator
        services.AddScoped<IAgentOrchestrator, AgentOrchestrator>();

        // Register the QC processor service
        services.AddScoped<IQCProcessorService, QCProcessorService>();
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
        var serviceName = _configuration.GetValue<string>("OpenTelemetry:ServiceName") ?? "SurveyQC-Processor";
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
            });
        }

        if (enableMetrics)
        {
            openTelemetryBuilder.WithMetrics(builder =>
            {
                builder
                    .SetResourceBuilder(resourceBuilder)
                    .AddRuntimeInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddAspNetCoreInstrumentation();
            });
        }
    }

    private void ConfigureSwagger(IServiceCollection services)
    {
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
        services.AddSwaggerGen(options =>
        {
            options.OperationFilter<SwaggerDefaultValues>();

            var xmlFilename = $"{typeof(Program).Assembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });
    }

    private void ConfigureSwaggerUI(WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            var apiVersionProvider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
            foreach (var description in apiVersionProvider.ApiVersionDescriptions)
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    description.GroupName.ToUpperInvariant());
            }
            options.RoutePrefix = "swagger";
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
}
