using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PatronResult.Infra;
using PatronResult.Models;
using PatronResult.Models.Validators;
using PatronResult.Services;
using PatronResult.Services.Interfaces;
using PatronResult.Shared.AutomapperProfiles;

namespace PatronResult
{
    public class Program
    {
        public static async Task<int> Main(string[] args)
        {
            using var host = CreateHostBuilder(args).Build();


            try
            {
                var processService = host.Services.GetRequiredService<IProcessService>();
                int result = await processService.ProcessAsync();

                return result; // Devuelve el código (0 = OK, distinto de 1 = error)
            }
            catch (Exception ex)
            {
                var logger = host.Services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "Ocurrió un error en la ejecución del proceso.");

                return -1;
            }
        }

        private static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureLogging((context, logging) =>
                {
                    logging.ClearProviders(); 
                    logging.AddLog4Net("log4net.config");
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddAutoMapper(typeof(EntidadEjemploProfile));
                    services.AddScoped<IProcessService, ProcessService>();
                    services.AddScoped<IProcessInfra, ProcessInfra>();
                    services.AddScoped<IValidator<EntidadEjemplo>, EntidadEjemploValidator>();
                    services.AddScoped<IValidator<DtoEjemplo>, DtoEjemploValidator>();
                });
    }
}