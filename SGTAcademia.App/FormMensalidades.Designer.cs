using System.Drawing;
using System.Windows.Forms;

namespace SGTAcademia.App.Forms
{
    partial class FormMensalidades
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dataGridView1;
        private ComboBox cmbAluno;
        private TextBox txtValor;
        private DateTimePicker dtVencimento;
        private CheckBox chkPago;
        private Button btnAdicionar;
        private Button btnExcluir;
        private Button btnMarcarPago;
        private Label lblQtdMensalidades;
        private Label lblTotalValor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            cmbAluno = new ComboBox();
            txtValor = new TextBox();
            dtVencimento = new DateTimePicker();
            chkPago = new CheckBox();
            btnAdicionar = new Button();
            btnExcluir = new Button();
            btnMarcarPago = new Button();
            lblQtdMensalidades = new Label();
            lblTotalValor = new Label();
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
            dataGridView1.Location = new Point(103, 67);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.DarkRed;
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(719, 260);
            dataGridView1.TabIndex = 0;
            // 
            // cmbAluno
            // 
            cmbAluno.Anchor = AnchorStyles.Bottom;
            cmbAluno.BackColor = Color.FromArgb(25, 25, 25);
            cmbAluno.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAluno.ForeColor = Color.White;
            cmbAluno.Location = new Point(144, 336);
            cmbAluno.Name = "cmbAluno";
            cmbAluno.Size = new Size(200, 31);
            cmbAluno.TabIndex = 1;
            // 
            // txtValor
            // 
            txtValor.Anchor = AnchorStyles.Bottom;
            txtValor.BackColor = Color.FromArgb(25, 25, 25);
            txtValor.ForeColor = Color.White;
            txtValor.Location = new Point(144, 382);
            txtValor.Name = "txtValor";
            txtValor.PlaceholderText = "Valor";
            txtValor.Size = new Size(145, 30);
            txtValor.TabIndex = 2;
            // 
            // dtVencimento
            // 
            dtVencimento.Anchor = AnchorStyles.Bottom;
            dtVencimento.CalendarForeColor = Color.White;
            dtVencimento.CalendarMonthBackground = Color.Black;
            dtVencimento.Location = new Point(419, 337);
            dtVencimento.Name = "dtVencimento";
            dtVencimento.Size = new Size(366, 30);
            dtVencimento.TabIndex = 3;
            // 
            // chkPago
            // 
            chkPago.Anchor = AnchorStyles.Bottom;
            chkPago.ForeColor = Color.White;
            chkPago.Location = new Point(419, 382);
            chkPago.Name = "chkPago";
            chkPago.Size = new Size(114, 28);
            chkPago.TabIndex = 4;
            chkPago.Text = "Pago";
            // 
            // btnAdicionar
            // 
            btnAdicionar.Anchor = AnchorStyles.Bottom;
            btnAdicionar.BackColor = Color.Gray;
            btnAdicionar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.ForeColor = Color.Black;
            btnAdicionar.Location = new Point(108, 473);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(200, 41);
            btnAdicionar.TabIndex = 5;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Bottom;
            btnExcluir.BackColor = Color.Gray;
            btnExcluir.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.ForeColor = Color.Black;
            btnExcluir.Location = new Point(343, 473);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(200, 41);
            btnExcluir.TabIndex = 6;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            // 
            // btnMarcarPago
            // 
            btnMarcarPago.Anchor = AnchorStyles.Bottom;
            btnMarcarPago.BackColor = Color.Gray;
            btnMarcarPago.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMarcarPago.ForeColor = Color.Black;
            btnMarcarPago.Location = new Point(585, 473);
            btnMarcarPago.Name = "btnMarcarPago";
            btnMarcarPago.Size = new Size(200, 41);
            btnMarcarPago.TabIndex = 7;
            btnMarcarPago.Text = "Marcar como Pago";
            btnMarcarPago.UseVisualStyleBackColor = false;
            btnMarcarPago.Click += btnMarcarPago_Click;
            // 
            // lblQtdMensalidades
            // 
            lblQtdMensalidades.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblQtdMensalidades.AutoSize = true;
            lblQtdMensalidades.BackColor = Color.Transparent;
            lblQtdMensalidades.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQtdMensalidades.ForeColor = Color.DimGray;
            lblQtdMensalidades.Location = new Point(139, 425);
            lblQtdMensalidades.Name = "lblQtdMensalidades";
            lblQtdMensalidades.Size = new Size(145, 28);
            lblQtdMensalidades.TabIndex = 8;
            lblQtdMensalidades.Text = "Quantidade: 0";
            // 
            // lblTotalValor
            // 
            lblTotalValor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalValor.AutoSize = true;
            lblTotalValor.BackColor = Color.Transparent;
            lblTotalValor.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalValor.ForeColor = Color.ForestGreen;
            lblTotalValor.Location = new Point(414, 425);
            lblTotalValor.Name = "lblTotalValor";
            lblTotalValor.Size = new Size(142, 28);
            lblTotalValor.TabIndex = 9;
            lblTotalValor.Text = "Total: R$ 0,00";
            // 
            // FormMensalidades
            // 
            BackColor = Color.Black;
            ClientSize = new Size(974, 550);
            Controls.Add(dataGridView1);
            Controls.Add(cmbAluno);
            Controls.Add(txtValor);
            Controls.Add(dtVencimento);
            Controls.Add(chkPago);
            Controls.Add(btnAdicionar);
            Controls.Add(btnExcluir);
            Controls.Add(btnMarcarPago);
            Controls.Add(lblQtdMensalidades);
            Controls.Add(lblTotalValor);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.White;
            Name = "FormMensalidades";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerenciador de Mensalidades";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}