namespace SGTAcademia.App
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ReaLTaiizor.ControlRenderer controlRenderer1 = new ReaLTaiizor.ControlRenderer();
            ReaLTaiizor.MSColorTable msColorTable1 = new ReaLTaiizor.MSColorTable();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            formMenuStrip1 = new ReaLTaiizor.Controls.FormMenuStrip();
            materialToolStripMenuItem1 = new ReaLTaiizor.Controls.MaterialToolStripMenuItem();
            mensalidadesToolStripMenuItem = new ToolStripMenuItem();
            alunosToolStripMenuItem = new ToolStripMenuItem();
            instrutoresToolStripMenuItem = new ToolStripMenuItem();
            agendamentosToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            pictureBox1 = new PictureBox();
            formMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // formMenuStrip1
            // 
            formMenuStrip1.ImageScalingSize = new Size(20, 20);
            formMenuStrip1.Items.AddRange(new ToolStripItem[] { materialToolStripMenuItem1, ajudaToolStripMenuItem, sobreToolStripMenuItem });
            formMenuStrip1.Location = new Point(3, 85);
            formMenuStrip1.Name = "formMenuStrip1";
            formMenuStrip1.Padding = new Padding(7, 3, 0, 3);
            controlRenderer1.ColorTable = msColorTable1;
            controlRenderer1.RoundedEdges = true;
            formMenuStrip1.Renderer = controlRenderer1;
            formMenuStrip1.Size = new Size(1103, 38);
            formMenuStrip1.TabIndex = 0;
            formMenuStrip1.Text = "formMenuStrip1";
            // 
            // materialToolStripMenuItem1
            // 
            materialToolStripMenuItem1.AutoSize = false;
            materialToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { mensalidadesToolStripMenuItem, alunosToolStripMenuItem, instrutoresToolStripMenuItem, agendamentosToolStripMenuItem });
            materialToolStripMenuItem1.ForeColor = Color.FromArgb(80, 80, 80);
            materialToolStripMenuItem1.Image = (Image)resources.GetObject("materialToolStripMenuItem1.Image");
            materialToolStripMenuItem1.Name = "materialToolStripMenuItem1";
            materialToolStripMenuItem1.Size = new Size(122, 32);
            materialToolStripMenuItem1.Text = "Cadastros";
            // 
            // mensalidadesToolStripMenuItem
            // 
            mensalidadesToolStripMenuItem.ForeColor = Color.FromArgb(80, 80, 80);
            mensalidadesToolStripMenuItem.Name = "mensalidadesToolStripMenuItem";
            mensalidadesToolStripMenuItem.Size = new Size(224, 26);
            mensalidadesToolStripMenuItem.Text = "Mensalidades";
            mensalidadesToolStripMenuItem.Click += mensalidadesToolStripMenuItem_Click;
            // 
            // alunosToolStripMenuItem
            // 
            alunosToolStripMenuItem.ForeColor = Color.FromArgb(80, 80, 80);
            alunosToolStripMenuItem.Name = "alunosToolStripMenuItem";
            alunosToolStripMenuItem.Size = new Size(224, 26);
            alunosToolStripMenuItem.Text = "Alunos";
            alunosToolStripMenuItem.Click += alunosToolStripMenuItem_Click;
            // 
            // instrutoresToolStripMenuItem
            // 
            instrutoresToolStripMenuItem.ForeColor = Color.FromArgb(80, 80, 80);
            instrutoresToolStripMenuItem.Name = "instrutoresToolStripMenuItem";
            instrutoresToolStripMenuItem.Size = new Size(224, 26);
            instrutoresToolStripMenuItem.Text = "Instrutores";
            instrutoresToolStripMenuItem.Click += instrutoresToolStripMenuItem_Click;
            // 
            // agendamentosToolStripMenuItem
            // 
            agendamentosToolStripMenuItem.ForeColor = Color.FromArgb(80, 80, 80);
            agendamentosToolStripMenuItem.Name = "agendamentosToolStripMenuItem";
            agendamentosToolStripMenuItem.Size = new Size(224, 26);
            agendamentosToolStripMenuItem.Text = "Agendamentos";
            agendamentosToolStripMenuItem.Click += agendamentosToolStripMenuItem_Click;
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.ForeColor = Color.FromArgb(80, 80, 80);
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(62, 32);
            ajudaToolStripMenuItem.Text = "Sobre";
            ajudaToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.ForeColor = Color.FromArgb(80, 80, 80);
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(66, 32);
            sobreToolStripMenuItem.Text = "Fechar";
            sobreToolStripMenuItem.Click += closeToolStripMenuItem_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "form.png");
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 85);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1103, 550);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1109, 642);
            Controls.Add(formMenuStrip1);
            Controls.Add(pictureBox1);
            MainMenuStrip = formMenuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Padding = new Padding(3, 85, 3, 4);
            Text = "SGTAcademia";
            formMenuStrip1.ResumeLayout(false);
            formMenuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.FormMenuStrip formMenuStrip1;
        private ReaLTaiizor.Controls.MaterialToolStripMenuItem materialToolStripMenuItem1;
        private ToolStripMenuItem mensalidadesToolStripMenuItem;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private ToolStripMenuItem sobreToolStripMenuItem;
        private ImageList imageList1;
        private ToolStripMenuItem alunosToolStripMenuItem;
        private PictureBox pictureBox1;
        private ToolStripMenuItem instrutoresToolStripMenuItem;
        private ToolStripMenuItem agendamentosToolStripMenuItem;
    }
}