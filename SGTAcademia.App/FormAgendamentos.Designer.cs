using Org.BouncyCastle.Asn1.Crmf;
using System.Xml.Linq;
using static ReaLTaiizor.Drawing.Poison.PoisonPaint;
using static System.Net.Mime.MediaTypeNames;

namespace SGTAcademia.App.Forms
{
    partial class FormAgendamentos
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cboAlunos;       
        private System.Windows.Forms.ComboBox cboInstrutores;  
        private System.Windows.Forms.Label lblAluno;
        private System.Windows.Forms.Label lblInstrutor;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnExcluir;

        private System.Windows.Forms.Label lblDataHora;
        private System.Windows.Forms.DateTimePicker dtpDataHora;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            cboAlunos = new ComboBox();
            cboInstrutores = new ComboBox();
            lblAluno = new Label();
            lblInstrutor = new Label();
            btnAdicionar = new Button();
            btnExcluir = new Button();
            lblDataHora = new Label();
            dtpDataHora = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(45, 45, 45);
            dataGridViewCellStyle1.SelectionBackColor = Color.DarkRed;
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.Black;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.DarkRed;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.DarkRed;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.DarkRed;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.DarkRed;
            dataGridView1.Location = new Point(33, 67);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.DarkRed;
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.Size = new Size(712, 250);
            dataGridView1.TabIndex = 0;
            // 
            // cboAlunos
            // 
            cboAlunos.Anchor = AnchorStyles.Bottom;
            cboAlunos.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAlunos.Location = new Point(33, 358);
            cboAlunos.Name = "cboAlunos";
            cboAlunos.Size = new Size(315, 31);
            cboAlunos.TabIndex = 1;
            // 
            // cboInstrutores
            // 
            cboInstrutores.Anchor = AnchorStyles.Bottom;
            cboInstrutores.DropDownStyle = ComboBoxStyle.DropDownList;
            cboInstrutores.Location = new Point(392, 358);
            cboInstrutores.Name = "cboInstrutores";
            cboInstrutores.Size = new Size(340, 31);
            cboInstrutores.TabIndex = 2;
            // 
            // lblAluno
            // 
            lblAluno.Anchor = AnchorStyles.Bottom;
            lblAluno.Location = new Point(33, 335);
            lblAluno.Name = "lblAluno";
            lblAluno.Size = new Size(315, 20);
            lblAluno.TabIndex = 1;
            lblAluno.Text = "Selecionar Aluno:";
            // 
            // lblInstrutor
            // 
            lblInstrutor.Anchor = AnchorStyles.Bottom;
            lblInstrutor.Location = new Point(392, 335);
            lblInstrutor.Name = "lblInstrutor";
            lblInstrutor.Size = new Size(340, 20);
            lblInstrutor.TabIndex = 2;
            lblInstrutor.Text = "Selecionar Instrutor:";
            // 
            // btnAdicionar
            // 
            btnAdicionar.Anchor = AnchorStyles.Bottom;
            btnAdicionar.BackColor = Color.Gray;
            btnAdicionar.Font = new System.Drawing.Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAdicionar.Location = new Point(230, 470);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(145, 41);
            btnAdicionar.TabIndex = 4;
            btnAdicionar.Text = "Agendar";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Bottom;
            btnExcluir.BackColor = Color.Gray;
            btnExcluir.Font = new System.Drawing.Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnExcluir.Location = new Point(400, 470);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(130, 41);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Cancelar";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // lblDataHora
            // 
            lblDataHora.Anchor = AnchorStyles.Bottom;
            lblDataHora.Location = new Point(33, 400);
            lblDataHora.Name = "lblDataHora";
            lblDataHora.Size = new Size(150, 30);
            lblDataHora.TabIndex = 3;
            lblDataHora.Text = "Data e Hora:";
            lblDataHora.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpDataHora
            // 
            dtpDataHora.Anchor = AnchorStyles.Bottom;
            dtpDataHora.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpDataHora.Format = DateTimePickerFormat.Custom;
            dtpDataHora.Location = new Point(189, 400);
            dtpDataHora.Name = "dtpDataHora";
            dtpDataHora.Size = new Size(213, 30);
            dtpDataHora.TabIndex = 3;
            // 
            // FormAgendamentos
            // 
            BackColor = SystemColors.Control;
            ClientSize = new Size(810, 540);
            Controls.Add(dataGridView1);
            Controls.Add(lblAluno);
            Controls.Add(cboAlunos);
            Controls.Add(lblInstrutor);
            Controls.Add(cboInstrutores);
            Controls.Add(lblDataHora);
            Controls.Add(dtpDataHora);
            Controls.Add(btnAdicionar);
            Controls.Add(btnExcluir);
            Font = new System.Drawing.Font("Segoe UI", 10.2F);
            Name = "FormAgendamentos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agendamentos";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }
    }
}