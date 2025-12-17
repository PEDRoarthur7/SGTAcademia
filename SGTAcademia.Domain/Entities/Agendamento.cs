using SGTAcademia.Domain.Base;

namespace SGTAcademia.Domain.Entities
{
    public class Agendamento : BaseEntity<int>
    {
        public Agendamento()
        {
        }

        public Agendamento(int id, DateTime dataHora, int alunoId, Aluno? aluno, int instrutorId, Instrutor? instrutor)
        {
            this.Id = id;
            this.DataHora = dataHora;
            this.AlunoId = alunoId; 
            this.Aluno = aluno;
            this.InstrutorId = instrutorId; 
            this.Instrutor = instrutor;
        }

        public DateTime DataHora { get; set; }
        public int AlunoId { get; set; } 
        public virtual Aluno? Aluno { get; set; }
        public int InstrutorId { get; set; } 
        public virtual Instrutor? Instrutor { get; set; }
    }
}