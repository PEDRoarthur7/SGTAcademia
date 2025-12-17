using SGTAcademia.Domain.Base;

namespace SGTAcademia.Domain.Entities
{
    public class Instrutor : BaseEntity<int>
    {
        public Instrutor()
        {
        }

        public Instrutor(int id, string? nome, string? telefone, string? formacao, int anosExperiencia)
        {
            this.Id = id;
            this.Nome = nome;
            this.Telefone = telefone;
            this.Formacao = formacao;
            this.AnosExperiencia = anosExperiencia;
        }

        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Formacao { get; set; }
        public int AnosExperiencia { get; set; }

        public virtual ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
    }
}