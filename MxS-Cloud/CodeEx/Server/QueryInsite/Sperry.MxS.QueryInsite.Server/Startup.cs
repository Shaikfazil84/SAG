using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Sperry.MxS.QueryInsite.Server.Domain.Interfaces;
using Sperry.MxS.QueryInsite.Server.Services;

namespace Sperry.MxS.QueryInsite.Server
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Register application services
            services.AddScoped<IQueryInsiteService, QueryInsiteService>();
            services.AddScoped<IInsiteRunImporter, InsiteRunImporter>();
            services.AddScoped<IInsiteUtil, InsiteUtil>();

            // Add CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                               .AllowAnyMethod()
                               .AllowAnyHeader();
                    });
            });

            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            // Register the Swagger generator, defining one or more Swagger documents
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "MxS QueryInsite API",
                    Version = "v1",
                    Description = "API for querying INSITE data in MxS",
                    Contact = new OpenApiContact
                    {
                        Name = "Sperry MxS Team",
                        Email = string.Empty
                    }
                });

                // Include XML comments for better documentation
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            // Enable CORS
            app.UseCors("AllowAll");

            // Enable middleware to serve generated Swagger as a JSON endpoint
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.)
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "MxS QueryInsite API V1");
                c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root (http://localhost:<port>/)
                c.DocumentTitle = "MxS QueryInsite API Documentation";
                // If you prefer Swagger UI at /swagger, comment out the RoutePrefix line above
            });

            app.UseHttpsRedirection();
            app.UseMvc();
        }
    }
}
