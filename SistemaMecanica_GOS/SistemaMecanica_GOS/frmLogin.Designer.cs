namespace SistemaMecanica_GOS
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            btnEntrar = new Button();
            lbLogin = new Label();
            lblSenha = new Label();
            txtSenha = new TextBox();
            txtLogin = new TextBox();
            SuspendLayout();
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(191, 357);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(197, 50);
            btnEntrar.TabIndex = 0;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // lbLogin
            // 
            lbLogin.AutoSize = true;
            lbLogin.BackColor = Color.Transparent;
            lbLogin.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbLogin.ForeColor = Color.Black;
            lbLogin.Location = new Point(96, 121);
            lbLogin.Name = "lbLogin";
            lbLogin.Size = new Size(120, 50);
            lbLogin.TabIndex = 1;
            lbLogin.Text = "Login";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.BackColor = Color.Transparent;
            lblSenha.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenha.ForeColor = SystemColors.ControlText;
            lblSenha.Location = new Point(96, 218);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(127, 50);
            lblSenha.TabIndex = 3;
            lblSenha.Text = "Senha";
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(229, 233);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(235, 35);
            txtSenha.TabIndex = 4;
            // 
            // txtLogin
            // 
            txtLogin.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLogin.Location = new Point(229, 136);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(235, 35);
            txtLogin.TabIndex = 5;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(578, 475);
            Controls.Add(txtLogin);
            Controls.Add(txtSenha);
            Controls.Add(lblSenha);
            Controls.Add(lbLogin);
            Controls.Add(btnEntrar);
            Name = "frmLogin";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEntrar;
        private Label lbLogin;
        private Label lblSenha;
        private TextBox txtSenha;
        private TextBox txtLogin;
    }
}
