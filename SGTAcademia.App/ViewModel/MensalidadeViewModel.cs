namespace SGTAcademia.App.ViewModel
{
    public class MensalidadeViewModel
    {
        public int Id { get; set; }
        public int IdAluno { get; set; }
        public string? Aluno { get; set; } // Nome do aluno

        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public bool Pago { get; set; }
    }
}