using SGTAcademia.Domain.Base;

namespace SGTAcademia.Domain.Entities
{
    public class Mensalidade : BaseEntity<int>
    {
        public Mensalidade() { }

        public Mensalidade(int id, int alunoId, Aluno? aluno, decimal valor, DateTime dataVencimento, bool pago)
        {
            this.Id = id;
            this.AlunoId = alunoId;
            this.Aluno = aluno;
            this.Valor = valor;
            this.DataVencimento = dataVencimento;
            this.Pago = pago;
        }

        public int AlunoId { get; set; }
        public virtual Aluno? Aluno { get; set; }

        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public bool Pago { get; set; }
    }
}