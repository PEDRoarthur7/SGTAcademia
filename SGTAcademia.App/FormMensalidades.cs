using ReaLTaiizor.Forms;
using SGTAcademia.App.ViewModel;
using SGTAcademia.Domain.Base;
using SGTAcademia.Domain.Entities;
using SGTAcademia.Services.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SGTAcademia.App.Forms
{
    public partial class FormMensalidades : MaterialForm
    {
        private readonly IBaseService<Mensalidade> _mensalidadeService;
        private readonly IBaseService<Aluno> _alunoService;
        private List<MensalidadeViewModel> _mensalidades;

        public FormMensalidades(IBaseService<Mensalidade> mensalidadeService, IBaseService<Aluno> alunoService)
        {
            InitializeComponent();
            _mensalidadeService = mensalidadeService;
            _alunoService = alunoService;

            // Configuração da Grid via código para garantir a seleção
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;

            CarregarAlunos();
            CarregarGrid();
        }

        private void CarregarAlunos()
        {
            cmbAluno.ValueMember = "Id";
            cmbAluno.DisplayMember = "Nome";
            cmbAluno.DataSource = _alunoService.Get<AlunoViewModel>().ToList();
            cmbAluno.SelectedIndex = -1;
        }

        // --- ESTE É O MÉTODO QUE VOCÊ DEVE SUBSTITUIR ---
        private void CarregarGrid()
        {
            try
            {
                // Busca as mensalidades incluindo o Aluno para não vir nulo
                _mensalidades = _mensalidadeService.Get<MensalidadeViewModel>(new List<string> { "Aluno" }).ToList();
                dataGridView1.DataSource = _mensalidades;

                // Atualiza as Labels de resumo
                lblQtdMensalidades.Text = $"Quantidade: {_mensalidades.Count}";

                // Calcula o total apenas das mensalidades que estão com Pago = true
                var totalRecebido = _mensalidades.Where(x => x.Pago).Sum(x => x.Valor);
                lblTotalValor.Text = $"Total Recebido: {totalRecebido:C2}";

                // Esconde o ID do aluno para o grid ficar limpo
                if (dataGridView1.Columns.Contains("IdAluno")) dataGridView1.Columns["IdAluno"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar grid: " + ex.Message);
            }
        }

        private void btnMarcarPago_Click(object sender, EventArgs e)
        {
            // Verifica se há uma linha selecionada
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma mensalidade na lista primeiro.");
                return;
            }

            try
            {
                // Pega o ID da mensalidade selecionada
                int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;

                // Busca a view completa (agora o mapeamento corrigido trará o IdAluno)
                var mensalidadeView = _mensalidadeService.GetById<MensalidadeViewModel>(id);

                if (mensalidadeView != null)
                {
                    mensalidadeView.Pago = !mensalidadeView.Pago; // Inverte o status

                    // Tenta atualizar no banco
                    _mensalidadeService.Update<MensalidadeViewModel, MensalidadeViewModel, MensalidadeValidator>(mensalidadeView);

                    // Recarrega o grid e o total
                    CarregarGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao alterar status: " + ex.Message, "Erro de Validação");
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAluno.SelectedValue == null) return;
                decimal.TryParse(txtValor.Text, out decimal valor);

                var dto = new MensalidadeViewModel
                {
                    IdAluno = (int)cmbAluno.SelectedValue,
                    Valor = valor,
                    DataVencimento = dtVencimento.Value,
                    Pago = chkPago.Checked
                };

                _mensalidadeService.Add<MensalidadeViewModel, MensalidadeViewModel, MensalidadeValidator>(dto);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LimparCampos()
        {
            txtValor.Clear();
            chkPago.Checked = false;
            cmbAluno.SelectedIndex = -1;
            txtValor.Focus();
        }
    }
}