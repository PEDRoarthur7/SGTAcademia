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
    public partial class FormAgendamentos : MaterialForm
    {
        // Utilização das interfaces genéricas conforme padrão IFSPStore
        private readonly IBaseService<Agendamento> _agendamentoService;
        private readonly IBaseService<Aluno> _alunoService;
        private readonly IBaseService<Instrutor> _instrutorService;

        public FormAgendamentos(IBaseService<Agendamento> agService,
                                IBaseService<Aluno> alService,
                                IBaseService<Instrutor> instService)
        {
            InitializeComponent();
            _agendamentoService = agService;
            _alunoService = alService;
            _instrutorService = instService;

            this.Load += (s, e) =>
            {
                CarregarCombos();
                CarregarGrid();
            };
        }

        private void CarregarCombos()
        {
            try
            {
                cboAlunos.ValueMember = "Id";
                cboAlunos.DisplayMember = "Nome";
                cboAlunos.DataSource = _alunoService.Get<AlunoViewModel>().ToList();

                cboInstrutores.ValueMember = "Id";
                cboInstrutores.DisplayMember = "Nome";
                cboInstrutores.DataSource = _instrutorService.Get<InstrutorViewModel>().ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarGrid()
        {
            try
            {
                var lista = _agendamentoService.Get<AgendamentoViewModel>(new List<string> { "Aluno", "Instrutor" }).ToList();
                dataGridView1.DataSource = lista;

                if (dataGridView1.Columns["IdAluno"] != null) dataGridView1.Columns["IdAluno"].Visible = false;
                if (dataGridView1.Columns["IdInstrutor"] != null) dataGridView1.Columns["IdInstrutor"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao carregar grid", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (cboAlunos.SelectedValue == null || cboInstrutores.SelectedValue == null)
            {
                MessageBox.Show("Selecione um Aluno e um Instrutor.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var novoAgendamento = new AgendamentoViewModel
                {
                    IdAluno = (int)cboAlunos.SelectedValue,
                    IdInstrutor = (int)cboInstrutores.SelectedValue,
                    DataHora = dtpDataHora.Value
                };

                _agendamentoService.Add<AgendamentoViewModel, AgendamentoViewModel, AgendamentoValidator>(novoAgendamento);

                MessageBox.Show("Agendamento realizado com sucesso!", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            var item = (AgendamentoViewModel)dataGridView1.SelectedRows[0].DataBoundItem;

            if (MessageBox.Show("Deseja realmente cancelar este agendamento?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _agendamentoService.Delete(item.Id);
                    CarregarGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erro ao excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}