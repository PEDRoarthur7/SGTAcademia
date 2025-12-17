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
    public partial class FormAlunos : MaterialForm
    {
        private readonly IBaseService<Aluno> _service;
        private int? _idEmEdicao = null;

        public FormAlunos(IBaseService<Aluno> service)
        {
            InitializeComponent();
            _service = service;
            CarregarDados();
        }

        private void CarregarDados()
        {
            var lista = _service.Get<AlunoViewModel>().ToList();
            dataGridView1.DataSource = lista;
            lblTotalAlunos.Text = $"Total de Alunos: {lista.Count}";
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (_idEmEdicao != null)
            {
                MessageBox.Show("Você está em modo de edição. Clique em 'Salvar Alterações' ou limpe os campos para cancelar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var novo = new AlunoViewModel
                {
                    Nome = txtNome.Text,
                    Telefone = txtTelefone.Text,
                    Email = txtEmail.Text,
                    CPF = txtCPF.Text,
                    DataMatricula = dtpDataMatricula.Value
                };

                _service.Add<AlunoViewModel, AlunoViewModel, AlunoValidator>(novo);

                MessageBox.Show("Aluno adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarDados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idEmEdicao == null)
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um aluno na tabela para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var item = (AlunoViewModel)dataGridView1.SelectedRows[0].DataBoundItem;

                txtNome.Text = item.Nome;
                txtTelefone.Text = item.Telefone;
                txtEmail.Text = item.Email;
                txtCPF.Text = item.CPF;
                if (item.DataMatricula.HasValue)
                    dtpDataMatricula.Value = item.DataMatricula.Value;

                _idEmEdicao = item.Id;
                btnEditar.Text = "Salvar Alterações";
            }
            else
            {
                try
                {
                    var alunoEditado = new AlunoViewModel
                    {
                        Id = _idEmEdicao.Value,
                        Nome = txtNome.Text,
                        Telefone = txtTelefone.Text,
                        Email = txtEmail.Text,
                        CPF = txtCPF.Text,
                        DataMatricula = dtpDataMatricula.Value
                    };

                    _service.Update<AlunoViewModel, AlunoViewModel, AlunoValidator>(alunoEditado);

                    MessageBox.Show("Aluno atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarDados();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            var item = (AlunoViewModel)dataGridView1.SelectedRows[0].DataBoundItem;

            if (MessageBox.Show($"Deseja realmente excluir o aluno {item.Nome}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
            txtEmail.Clear();
            txtCPF.Clear();
            dtpDataMatricula.Value = DateTime.Now;

            _idEmEdicao = null;
            btnEditar.Text = "Editar";
            txtNome.Focus();
        }
    }
}