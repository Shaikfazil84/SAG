using System.Net;

namespace MxSTokenGenerator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            const string OktaOldSchemeName = "OktaOldJwtToken";
            var builder = WebApplication.CreateBuilder(args);
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            builder.WebHost.UseUrls("http://*:4200");

            builder.Services.AddSingleton<IMxSAuthenticationService, MxSAuthenticationService>();
            
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                   builder.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials());
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("CorsPolicy");

            app.UseDefaultFiles();

            app.UseStaticFiles();

            app.MapControllers();

            app.MapGet("/", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });

            app.MapGet("/login/callback", async (context) =>
            {
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync("wwwroot/index.html");
            });

            app.Run();
        }
    }
}