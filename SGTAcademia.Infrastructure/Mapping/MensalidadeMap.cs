using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGTAcademia.Domain.Entities;

namespace SGTAcademia.Repository.Mapping
{
    public class MensalidadeMap : IEntityTypeConfiguration<Mensalidade>
    {
        public void Configure(EntityTypeBuilder<Mensalidade> builder)
        {
            builder.ToTable("Mensalidade");

            builder.HasKey(prop => prop.Id);

            builder.Property(prop => prop.Valor)
                .IsRequired()
                .HasColumnType("decimal(10,2)");

            builder.Property(prop => prop.DataVencimento)
                .IsRequired();

            builder.HasOne(prop => prop.Aluno)
                .WithMany(prop => prop.Mensalidades)
                .HasForeignKey(prop => prop.AlunoId);
        }
    }
}