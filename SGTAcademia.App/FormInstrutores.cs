using ReaLTaiizor.Forms;
using SGTAcademia.App.ViewModel;
using SGTAcademia.Domain.Base;
using SGTAcademia.Domain.Entities;
using SGTAcademia.Services.Validators;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SGTAcademia.App.Forms
{
    public partial class FormInstrutores : MaterialForm
    {
        private readonly IBaseService<Instrutor> _service;
        private int? _idEmEdicao = null;

        public FormInstrutores(IBaseService<Instrutor> service)
        {
            InitializeComponent();
            _service = service;
            CarregarDados();
        }

        private void CarregarDados()
        {
            var lista = _service.Get<InstrutorViewModel>().ToList();
            dataGridView1.DataSource = lista;
            lblTotalInstrutores.Text = $"Total de Instrutores: {lista.Count}";
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (_idEmEdicao != null)
            {
                MessageBox.Show("Finalize a edição atual antes de adicionar um novo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int.TryParse(txtExperiencia.Text, out int experiencia);

                var novo = new InstrutorViewModel
                {
                    Nome = txtNome.Text,
                    Telefone = txtTelefone.Text,
                    Formacao = txtFormacao.Text,
                    AnosExperiencia = experiencia
                };

                _service.Add<InstrutorViewModel, InstrutorViewModel, InstrutorValidator>(novo);

                MessageBox.Show("Instrutor adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro na Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idEmEdicao == null)
            {
                if (dataGridView1.SelectedRows.Count == 0) return;

                var item = (InstrutorViewModel)dataGridView1.SelectedRows[0].DataBoundItem;

                txtNome.Text = item.Nome;
                txtTelefone.Text = item.Telefone;
                txtFormacao.Text = item.Formacao;
                txtExperiencia.Text = item.AnosExperiencia.ToString();

                _idEmEdicao = item.Id;
                btnEditar.Text = "Salvar Alterações";
            }
            else
            {
                try
                {
                    int.TryParse(txtExperiencia.Text, out int experiencia);

                    var instrutorEditado = new InstrutorViewModel
                    {
                        Id = _idEmEdicao.Value,
                        Nome = txtNome.Text,
                        Telefone = txtTelefone.Text,
                        Formacao = txtFormacao.Text,
                        AnosExperiencia = experiencia
                    };

                    _service.Update<InstrutorViewModel, InstrutorViewModel, InstrutorValidator>(instrutorEditado);

                    MessageBox.Show("Instrutor atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarDados();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erro na Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            var item = (InstrutorViewModel)dataGridView1.SelectedRows[0].DataBoundItem;

            if (MessageBox.Show($"Deseja realmente excluir o instrutor {item.Nome}?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _service.Delete(item.Id);
                LimparCampos();
                CarregarDados();
            }
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtTelefone.Clear();
            txtFormacao.Clear();
            txtExperiencia.Clear();

            _idEmEdicao = null;
            btnEditar.Text = "Editar";
            txtNome.Focus();
        }
    }
}