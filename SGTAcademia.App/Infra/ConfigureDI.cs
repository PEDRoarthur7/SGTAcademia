using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using SGTAcademia.App.Forms;
using SGTAcademia.App.ViewModel;
using SGTAcademia.Domain.Base;
using SGTAcademia.Domain.Entities;
using SGTAcademia.Repository.Context;
using SGTAcademia.Repository.Repositories;
using SGTAcademia.Services.Services;
using System;
using System.IO;

namespace SGTAcademia.App.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection services;
        public static IServiceProvider? serviceProvider;

        public static void ConfigureServices()
        {
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var dbConfigFile = Path.Combine(basePath, "Config", "DBConfig.txt");

            if (!File.Exists(dbConfigFile))
            {
                throw new FileNotFoundException($"Arquivo de configuração não encontrado em: {dbConfigFile}");
            }

            var strCon = File.ReadAllText(dbConfigFile);
            services = new ServiceCollection();

            services.AddDbContext<AcademiaDbContext>(options =>
            {
                options.LogTo(Console.WriteLine);
                options.UseMySQL(strCon);
            });

            // Registro dos Repositórios Genéricos
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

            // Registro dos Serviços Genéricos
            services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));

            // Registro dos Formulários
            services.AddTransient<MainForm>();
            services.AddTransient<FormAlunos>();
            services.AddTransient<FormInstrutores>();
            services.AddTransient<FormAgendamentos>();
            services.AddTransient<FormMensalidades>();

            // Configuração Centralizada do AutoMapper
            services.AddSingleton(new MapperConfiguration(config =>
            {
                // --- ALUNO E INSTRUTOR ---
                // O ReverseMap garante a ida e volta simples
                config.CreateMap<Aluno, AlunoViewModel>().ReverseMap();
                config.CreateMap<Instrutor, InstrutorViewModel>().ReverseMap();

                // --- AGENDAMENTO ---
                config.CreateMap<Agendamento, AgendamentoViewModel>()
                    .ForMember(d => d.Aluno, d => d.MapFrom(src => src.Aluno != null ? src.Aluno.Nome : string.Empty))
                    .ForMember(d => d.IdAluno, d => d.MapFrom(src => src.AlunoId))
                    .ForMember(d => d.Instrutor, d => d.MapFrom(src => src.Instrutor != null ? src.Instrutor.Nome : string.Empty))
                    .ForMember(d => d.IdInstrutor, d => d.MapFrom(src => src.InstrutorId));

                config.CreateMap<AgendamentoViewModel, Agendamento>()
                    .ForMember(d => d.Id, d => d.MapFrom(src => src.Id)) // Garante que o ID da edição não se perca
                    .ForMember(d => d.AlunoId, d => d.MapFrom(src => src.IdAluno))
                    .ForMember(d => d.InstrutorId, d => d.MapFrom(src => src.IdInstrutor))
                    .ForMember(d => d.Aluno, d => d.Ignore())
                    .ForMember(d => d.Instrutor, d => d.Ignore());

                // --- MENSALIDADE ---
                config.CreateMap<Mensalidade, MensalidadeViewModel>()
                    .ForMember(d => d.Aluno, d => d.MapFrom(src => src.Aluno != null ? src.Aluno.Nome : string.Empty))
                    .ForMember(d => d.IdAluno, d => d.MapFrom(src => src.AlunoId));

                config.CreateMap<MensalidadeViewModel, Mensalidade>()
                    .ForMember(d => d.Id, d => d.MapFrom(src => src.Id)) // Crucial para o botão 'Alterar Status'
                    .ForMember(d => d.AlunoId, d => d.MapFrom(src => src.IdAluno))
                    .ForMember(d => d.Aluno, d => d.Ignore());

            }, NullLoggerFactory.Instance).CreateMapper());

            serviceProvider = services.BuildServiceProvider();
        }
    }
}