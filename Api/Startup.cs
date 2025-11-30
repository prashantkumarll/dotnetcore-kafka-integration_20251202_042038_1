using Api.Services;
using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // Registers services into DI
        public void ConfigureServices(IServiceCollection services)
        {
            // Register controllers (replaces AddMvc/CompatibilityVersion in old templates)
            services.AddControllers();

            // Bind configs from configuration - use Get<Dictionary> for dot-notation support
            var producerConfigDict = Configuration.GetSection("producer").Get<Dictionary<string, string>>();
            var consumerConfigDict = Configuration.GetSection("consumer").Get<Dictionary<string, string>>();

            // Create ServiceBusClient using connection string from producer config or app settings
            string serviceBusConnectionString = null;
            if (producerConfigDict != null && producerConfigDict.TryGetValue("connectionString", out var cs))
            {
                serviceBusConnectionString = cs;
            }
            else
            {
                serviceBusConnectionString = Configuration.GetValue<string>("ServiceBusConnectionString");
            }

            var serviceBusClient = new ServiceBusClient(serviceBusConnectionString ?? throw new InvalidOperationException("ServiceBus connection string not configured."));
            services.AddSingleton(serviceBusClient);

            // Map consumer configuration dictionary to ServiceBusProcessorOptions
            var processorOptions = new ServiceBusProcessorOptions();
            if (consumerConfigDict != null && consumerConfigDict.TryGetValue("AutoCompleteMessages", out var autoComplete))
            {
                if (bool.TryParse(autoComplete, out var ac))
                {
                    processorOptions.AutoCompleteMessages = ac;
                }
            }
            services.AddSingleton(processorOptions);

            // Register the hosted/background service
            services.AddHostedService<ProcessOrdersService>();
        }

        // Configure the HTTP request pipeline
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                // HSTS for non-development environments
                app.UseHsts();
            }

            // Uncomment if you want automatic redirect to HTTPS
            // app.UseHttpsRedirection();

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
