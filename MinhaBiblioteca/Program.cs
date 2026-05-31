using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MinhaBiblioteca.UI;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Forms;

namespace MinhaBiblioteca
{
    [ExcludeFromCodeCoverage]
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [System.STAThread]
        static void Main()
        {            
            ApplicationConfiguration.Initialize();

            //var host = CreateHostBuilder().Build();
            Application.Run(new FormPrincipal());
            // Application.Run(new AccordionShellForm(host.Services));
        }
        /*
        static IHostBuilder CreateHostBuilder()
        {
            var builder = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddTransient<Views.DataGridView>();
                    services.AddTransient<Views.AltEditFormView>();
                    services.AddSingleton<ICommonDataService>(new DataService());
                });
            return builder;
        }
        */
    }
}