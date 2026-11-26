using Sperry.SurveyCombiner.Core.Common.Constants;
using Sperry.SurveyCombiner.Core.Common.Helpers;
using Sperry.SurveyCombiner.WebApp.Server.Extensions;
using Sperry.SurveyCombiner.WebApp.Services;

namespace Sperry.SurveyCombiner.WebApp.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration.SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile($"appsettings.json", optional: false)
                .AddJsonFile(EnvironmentHelper.GetConfigFileName(), optional: false)
                .Build();

            builder.WebHost.UseUrls(SurveyCombinerConstants.WebAppUrl);
            builder.Services.RegisterServices(builder.Configuration);
            builder.WebHost.ConfigureKestrel(serverOptions =>
            {
                serverOptions.Limits.MaxRequestBodySize = null;
            });

            var app = builder.Build();
            app.UseExceptionHandler(RouteMapConstants.ErrorControllerRoute);
            app.UseHttpsRedirection();
            app.UseCors(SurveyCombinerConstants.CorsPolicyName);
            app.UseAuthentication();
            app.UseAuthorization();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseStaticFiles();

            app.UseDefaultFiles();

            app.MapControllers();

            app.MapHub<BroadcastHub>(BroadcastMethodNames.BroadCastHubName);

            app.MapGet("/home", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });

            app.MapGet("/login/callback", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });
            app.MapGet("/", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });

            app.Run();
        }
    }
}
