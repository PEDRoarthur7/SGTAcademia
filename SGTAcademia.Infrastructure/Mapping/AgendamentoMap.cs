using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGTAcademia.Domain.Entities;

namespace SGTAcademia.Repository.Mapping
{
    public class AgendamentoMap : IEntityTypeConfiguration<Agendamento>
    {
        public void Configure(EntityTypeBuilder<Agendamento> builder)
        {
            builder.ToTable("Agendamento");

            builder.HasKey(prop => prop.Id);

            builder.HasOne(prop => prop.Aluno);
            builder.HasOne(prop => prop.Instrutor);
        }
    }
}