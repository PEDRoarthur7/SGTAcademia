namespace SGTAcademia.App.ViewModel
{
    public class AgendamentoViewModel
    {
        public int Id { get; set; }
        public DateTime DataHora { get; set; }

        public int IdAluno { get; set; }
        public string? Aluno { get; set; } // Nome do aluno

        public int IdInstrutor { get; set; }
        public string? Instrutor { get; set; } // Nome do instrutor
    }
}