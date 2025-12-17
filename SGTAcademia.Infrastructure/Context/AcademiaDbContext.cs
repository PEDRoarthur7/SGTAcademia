using Microsoft.EntityFrameworkCore;
using SGTAcademia.Domain.Entities;
using SGTAcademia.Repository.Mapping;

namespace SGTAcademia.Repository.Context
{
    public class AcademiaDbContext : DbContext
    {
        public AcademiaDbContext(DbContextOptions<AcademiaDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Mensalidade> Mensalidades { get; set; }
        public DbSet<Instrutor> Instrutores { get; set; }
        public DbSet<Agendamento> Agendamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Aluno>(new AlunoMap().Configure);
            modelBuilder.Entity<Instrutor>(new InstrutorMap().Configure);
            modelBuilder.Entity<Agendamento>(new AgendamentoMap().Configure);
            modelBuilder.Entity<Mensalidade>(new MensalidadeMap().Configure);
        }
    }
}