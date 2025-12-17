using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
using SGTAcademia.App.Forms;
using SGTAcademia.App.Infra;

namespace SGTAcademia.App
{
    public partial class MainForm : MaterialForm
    {
        private readonly IServiceProvider _serviceProvider;

        public MainForm()
        {
            InitializeComponent();
            _serviceProvider = ConfigureDI.serviceProvider!;
        }

        private void mensalidadesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<FormMensalidades>();
            form.ShowDialog();
        }

        private void alunosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<FormAlunos>();
            form.ShowDialog();
        }

        private void instrutoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<FormInstrutores>();
            form.ShowDialog();
        }

        private void agendamentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<FormAgendamentos>();
            form.ShowDialog();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Trabalho final de Programação Orientada a Eventos.", "Sobre", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}