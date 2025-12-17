using SGTAcademia.App.Infra;
using Microsoft.Extensions.DependencyInjection;

namespace SGTAcademia.App
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Inicializa a configuração de Injeção de Dependência
            ConfigureDI.ConfigureServices();

            ApplicationConfiguration.Initialize();

            // Resolve a instância do MainForm a partir do container de serviços
            var mainForm = ConfigureDI.serviceProvider?.GetRequiredService<MainForm>();

            if (mainForm != null)
            {
                Application.Run(mainForm);
            }
        }
    }
}