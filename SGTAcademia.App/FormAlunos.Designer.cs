namespace SGTAcademia.App.Forms
{
    partial class FormAlunos
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtCPF;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnExcluir;

        private System.Windows.Forms.Label lblDataMatricula;
        private System.Windows.Forms.DateTimePicker dtpDataMatricula;
        private System.Windows.Forms.Label lblTotalAlunos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            txtNome = new TextBox();
            txtCPF = new TextBox();
            txtTelefone = new TextBox();
            txtEmail = new TextBox();
            btnAdicionar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            lblDataMatricula = new Label();
            dtpDataMatricula = new DateTimePicker();
            lblTotalAlunos = new Label();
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
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.DarkRed;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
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
            // txtNome
            // 
            txtNome.Anchor = AnchorStyles.Bottom;
            txtNome.Location = new Point(33, 340);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome";
            txtNome.Size = new Size(315, 30);
            txtNome.TabIndex = 1;
            // 
            // txtCPF
            // 
            txtCPF.Anchor = AnchorStyles.Bottom;
            txtCPF.Location = new Point(392, 340);
            txtCPF.Name = "txtCPF";
            txtCPF.PlaceholderText = "CPF";
            txtCPF.Size = new Size(340, 30);
            txtCPF.TabIndex = 2;
            // 
            // txtTelefone
            // 
            txtTelefone.Anchor = AnchorStyles.Bottom;
            txtTelefone.Location = new Point(33, 383);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.PlaceholderText = "Telefone";
            txtTelefone.Size = new Size(315, 30);
            txtTelefone.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Bottom;
            txtEmail.Location = new Point(392, 383);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(340, 30);
            txtEmail.TabIndex = 4;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Anchor = AnchorStyles.Bottom;
            btnAdicionar.BackColor = Color.Gray;
            btnAdicionar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.ForeColor = Color.Black;
            btnAdicionar.Location = new Point(131, 470);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(145, 41);
            btnAdicionar.TabIndex = 7;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Bottom;
            btnEditar.BackColor = Color.Gray;
            btnEditar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(292, 470);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(142, 41);
            btnEditar.TabIndex = 8;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Bottom;
            btnExcluir.BackColor = Color.Gray;
            btnExcluir.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.Location = new Point(451, 470);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(130, 41);
            btnExcluir.TabIndex = 9;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // lblDataMatricula
            // 
            lblDataMatricula.Anchor = AnchorStyles.Bottom;
            lblDataMatricula.Location = new Point(33, 425);
            lblDataMatricula.Name = "lblDataMatricula";
            lblDataMatricula.Size = new Size(150, 30);
            lblDataMatricula.TabIndex = 5;
            lblDataMatricula.Text = "Data Matrícula:";
            // 
            // dtpDataMatricula
            // 
            dtpDataMatricula.Anchor = AnchorStyles.Bottom;
            dtpDataMatricula.Format = DateTimePickerFormat.Short;
            dtpDataMatricula.Location = new Point(189, 424);
            dtpDataMatricula.Name = "dtpDataMatricula";
            dtpDataMatricula.Size = new Size(200, 30);
            dtpDataMatricula.TabIndex = 6;
            // 
            // lblTotalAlunos
            // 
            lblTotalAlunos.Anchor = AnchorStyles.Bottom;
            lblTotalAlunos.AutoSize = true;
            lblTotalAlunos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalAlunos.ForeColor = SystemColors.ControlDarkDark;
            lblTotalAlunos.Location = new Point(409, 427);
            lblTotalAlunos.Name = "lblTotalAlunos";
            lblTotalAlunos.Size = new Size(182, 28);
            lblTotalAlunos.TabIndex = 10;
            lblTotalAlunos.Text = "Total de Alunos: 0";
            // 
            // FormAlunos
            // 
            BackColor = SystemColors.Control;
            ClientSize = new Size(810, 540);
            Controls.Add(dataGridView1);
            Controls.Add(txtNome);
            Controls.Add(txtCPF);
            Controls.Add(txtTelefone);
            Controls.Add(txtEmail);
            Controls.Add(lblDataMatricula);
            Controls.Add(dtpDataMatricula);
            Controls.Add(btnAdicionar);
            Controls.Add(btnEditar);
            Controls.Add(btnExcluir);
            Controls.Add(lblTotalAlunos);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FormAlunos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Alunos";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}