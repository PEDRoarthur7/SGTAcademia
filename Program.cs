using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using SGT.WinForms.Infrastructure.Data;
using SGT.WinForms.Application.Interfaces;
using SGT.WinForms.Application.Services;
using SGT.WinForms.Application.Mapping;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Connection string: ajuste conforme seu MySQL
                var conn = "Server=localhost;Database=sgt_academia;User=root;Password=senha;";

                services.AddDbContext<AppDbContext>(options =>
                    options.UseMySQL(conn)); // use UseMySql/UseMySQL conforme provider

                services.AddAutoMapper(typeof(MappingProfile));

                // Validators (FluentValidation) - registre se precisar
                // services.AddTransient<IValidator<CreateAlunoDto>, CreateAlunoDtoValidator>();

                // Serviços / Repositórios
                services.AddScoped<IAlunoService, AlunoService>();

                // Forms
                services.AddScoped<MainForm>();
                services.AddScoped<AlunoForm>();
            })
            .Build();

        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var main = host.Services.GetRequiredService<MainForm>();
        Application.Run(main);
    }
}