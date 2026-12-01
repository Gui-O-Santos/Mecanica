namespace WinFormsApp1
{
    partial class frmPrincipal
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
            menuStrip1 = new MenuStrip();
            cadastroToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            lblBemVindo = new Label();
            lblData = new Label();
            lblHora = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastroToolStripMenuItem, sobreToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1166, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastroToolStripMenuItem
            // 
            cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            cadastroToolStripMenuItem.Size = new Size(66, 20);
            cadastroToolStripMenuItem.Text = "Cadastro";
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(63, 20);
            sobreToolStripMenuItem.Text = "Sisitema";
            // 
            // lblBemVindo
            // 
            lblBemVindo.AutoSize = true;
            lblBemVindo.BackColor = Color.Transparent;
            lblBemVindo.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBemVindo.ForeColor = SystemColors.Control;
            lblBemVindo.Location = new Point(408, 105);
            lblBemVindo.Name = "lblBemVindo";
            lblBemVindo.Size = new Size(0, 50);
            lblBemVindo.TabIndex = 1;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.BackColor = Color.Transparent;
            lblData.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblData.ForeColor = SystemColors.Control;
            lblData.Location = new Point(341, 196);
            lblData.Name = "lblData";
            lblData.Size = new Size(322, 30);
            lblData.TabIndex = 2;
            lblData.Text = "terça, 17 de Novembro de 2026";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.BackColor = Color.Transparent;
            lblHora.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblHora.ForeColor = SystemColors.Control;
            lblHora.Location = new Point(737, 196);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(86, 30);
            lblHora.TabIndex = 3;
            lblHora.Text = "lblHora";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Sistema.Properties.Resources.Fundo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1166, 671);
            Controls.Add(lblHora);
            Controls.Add(lblData);
            Controls.Add(lblBemVindo);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmPrincipal";
            Text = "Painel";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastroToolStripMenuItem;
        private ToolStripMenuItem sobreToolStripMenuItem;
        private Label lblBemVindo;
        private Label lblData;
        private Label lblHora;
        private System.Windows.Forms.Timer timer1;
    }
}