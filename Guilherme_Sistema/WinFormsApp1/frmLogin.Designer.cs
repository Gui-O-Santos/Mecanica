namespace WinFormsApp1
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
            Label lblTitulo;
            Label lblUser;
            Label lblSenha;
            txbUser = new TextBox();
            txbSenha = new TextBox();
            button1 = new Button();
            lblTitulo = new Label();
            lblUser = new Label();
            lblSenha = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.Control;
            lblTitulo.Location = new Point(65, 43);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(312, 50);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Acesse o sistema";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.BackColor = Color.Transparent;
            lblUser.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUser.ForeColor = SystemColors.Control;
            lblUser.Location = new Point(87, 154);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(75, 37);
            lblUser.TabIndex = 2;
            lblUser.Text = "User";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.BackColor = Color.Transparent;
            lblSenha.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenha.ForeColor = SystemColors.Control;
            lblSenha.Location = new Point(88, 231);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(94, 37);
            lblSenha.TabIndex = 4;
            lblSenha.Text = "Senha";
            // 
            // txbUser
            // 
            txbUser.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbUser.Location = new Point(199, 155);
            txbUser.Name = "txbUser";
            txbUser.Size = new Size(159, 39);
            txbUser.TabIndex = 1;
            // 
            // txbSenha
            // 
            txbSenha.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbSenha.Location = new Point(200, 232);
            txbSenha.Name = "txbSenha";
            txbSenha.PasswordChar = '*';
            txbSenha.Size = new Size(159, 39);
            txbSenha.TabIndex = 3;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(88, 325);
            button1.Name = "button1";
            button1.Size = new Size(270, 44);
            button1.TabIndex = 5;
            button1.Text = "Entrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Sistema.Properties.Resources.Fundo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(446, 502);
            Controls.Add(button1);
            Controls.Add(lblSenha);
            Controls.Add(txbSenha);
            Controls.Add(lblUser);
            Controls.Add(txbUser);
            Controls.Add(lblTitulo);
            Name = "frmLogin";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txbUser;
        private TextBox txbSenha;
        private Button button1;
    }
}
