using SGTAcademia.Domain.Base;

namespace SGTAcademia.Domain.Entities
{
    public class Aluno : BaseEntity<int>
    {
        public Aluno()
        {
        }

        public Aluno(int id, string? nome, string? telefone, string? email, string? cpf, DateTime? dataMatricula)
        {
            this.Id = id;
            this.Nome = nome;
            this.Telefone = telefone;
            this.Email = email;
            this.CPF = cpf;
            this.DataMatricula = dataMatricula;
        }

        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? CPF { get; set; }
        public DateTime? DataMatricula { get; set; }

        public virtual ICollection<Mensalidade> Mensalidades { get; set; } = new List<Mensalidade>();
    }
}