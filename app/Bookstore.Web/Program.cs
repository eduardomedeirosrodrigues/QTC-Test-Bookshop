
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Data.Entity;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;
using WebOptimizer;
using Microsoft.Extensions.Options;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add database connection string from Web.config
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        // Configure JSON serialization if needed
                    });

                // Entity Framework 6 doesn't need explicit registration in .NET Core
                // The DbContext will be configured when it's used

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Add global filters if needed
                    });

                // Add bundling capabilities
                builder.Services.AddWebOptimizer(pipeline =>
                {
                    // Configure bundles here similar to BundleConfig.RegisterBundles
                });

                // Add application settings from Web.config
                builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

                // Add logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();
                builder.Logging.AddEventSourceLogger();

                // Configure database connection string
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    // Register Entity Framework connection
                    builder.Services.AddScoped<DbContext>(provider =>
                    {
                        // Replace with your actual DbContext implementation
                        // return new YourDbContext(connectionString);
                        return null;
                    });
                }

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();
                app.UseWebOptimizer();

                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();

                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapControllerRoute(
                        name: "areas",
                        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");
                });

                // Global error handling
                app.Use(async (context, next) =>
                {
                    try
                    {
                        await next();
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(ex, "Unhandled exception occurred");
                        throw;
                    }
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class AppSettings
        {
            // Add properties that match your configuration settings
            // For example:
            public string SiteName { get; set; }
            public string ApiUrl { get; set; }
            public bool EnableFeatureX { get; set; }
            // Add more properties as needed
        }
    }