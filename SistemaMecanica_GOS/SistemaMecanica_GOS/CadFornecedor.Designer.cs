namespace SistemaMecanica_GOS
{
    partial class CadFornecedor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadFornecedor));
            ptb = new PictureBox();
            cbbEstado = new ComboBox();
            txbPais = new TextBox();
            lblPais = new Label();
            btnCancelar = new Button();
            btnLimpar = new Button();
            lblCadastroFornecedor = new Label();
            lblEndeço = new Label();
            txbEmail = new TextBox();
            lblEmail = new Label();
            txbTelefone = new TextBox();
            lblTelefone = new Label();
            lblEstado = new Label();
            txbCidade = new TextBox();
            lblCidade = new Label();
            txbBairro = new TextBox();
            lblBairro = new Label();
            txbNº = new TextBox();
            lblNº = new Label();
            txbRuaAvenida = new TextBox();
            lblRuaAvenida = new Label();
            txbCEP = new TextBox();
            lblCEP = new Label();
            lblDataNascimento = new Label();
            txbNome = new TextBox();
            lblCodigo = new Label();
            btnCadastrar = new Button();
            txbCodigo = new TextBox();
            lblNome = new Label();
            textBox1 = new TextBox();
            txbComplemento = new TextBox();
            lblComplemento = new Label();
            ((System.ComponentModel.ISupportInitialize)ptb).BeginInit();
            SuspendLayout();
            // 
            // ptb
            // 
            ptb.BackgroundImage = (Image)resources.GetObject("ptb.BackgroundImage");
            ptb.BackgroundImageLayout = ImageLayout.Stretch;
            ptb.InitialImage = null;
            ptb.Location = new Point(502, 83);
            ptb.Name = "ptb";
            ptb.Size = new Size(263, 152);
            ptb.TabIndex = 73;
            ptb.TabStop = false;
            // 
            // cbbEstado
            // 
            cbbEstado.FormattingEnabled = true;
            cbbEstado.Items.AddRange(new object[] { "Acre", "Alagoas", "Amapá", "Amazonas", "Bahia", "Ceará", "Distrito Federal", "Espírito Santo", "Goiás", "Maranhão", "Mato Grosso", "Mato Grosso do Sul", "Minas Gerais", "Pará", "Paraíba", "Paraná", "Pernambuco", "Piauí", "Rio de Janeiro", "Rio Grande do Norte", "Rio Grande do Sul", "Rondônia", "Roraima", "Santa Catarina", "São Paulo", "Sergipe", "Tocantins" });
            cbbEstado.Location = new Point(71, 366);
            cbbEstado.Name = "cbbEstado";
            cbbEstado.Size = new Size(199, 23);
            cbbEstado.TabIndex = 72;
            // 
            // txbPais
            // 
            txbPais.Location = new Point(71, 408);
            txbPais.Name = "txbPais";
            txbPais.Size = new Size(199, 23);
            txbPais.TabIndex = 71;
            // 
            // lblPais
            // 
            lblPais.AutoSize = true;
            lblPais.BackColor = Color.Transparent;
            lblPais.ForeColor = SystemColors.ControlLightLight;
            lblPais.Location = new Point(23, 416);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(28, 15);
            lblPais.TabIndex = 70;
            lblPais.Text = "Pais";
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(640, 424);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(125, 44);
            btnCancelar.TabIndex = 69;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(640, 257);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(125, 44);
            btnLimpar.TabIndex = 68;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // lblCadastroFornecedor
            // 
            lblCadastroFornecedor.AutoSize = true;
            lblCadastroFornecedor.BackColor = Color.Transparent;
            lblCadastroFornecedor.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastroFornecedor.ForeColor = SystemColors.ControlLightLight;
            lblCadastroFornecedor.Location = new Point(2, 9);
            lblCadastroFornecedor.Name = "lblCadastroFornecedor";
            lblCadastroFornecedor.Size = new Size(565, 65);
            lblCadastroFornecedor.TabIndex = 64;
            lblCadastroFornecedor.Text = "Cadastro de Fornecedor";
            // 
            // lblEndeço
            // 
            lblEndeço.AutoSize = true;
            lblEndeço.BackColor = Color.Transparent;
            lblEndeço.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndeço.ForeColor = SystemColors.ControlLightLight;
            lblEndeço.Location = new Point(229, 272);
            lblEndeço.Name = "lblEndeço";
            lblEndeço.Size = new Size(95, 25);
            lblEndeço.TabIndex = 63;
            lblEndeço.Text = "Endereço";
            // 
            // txbEmail
            // 
            txbEmail.Location = new Point(80, 220);
            txbEmail.Name = "txbEmail";
            txbEmail.Size = new Size(316, 23);
            txbEmail.TabIndex = 62;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.ForeColor = SystemColors.ControlLightLight;
            lblEmail.Location = new Point(33, 220);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(41, 15);
            lblEmail.TabIndex = 61;
            lblEmail.Text = "E-mail";
            // 
            // txbTelefone
            // 
            txbTelefone.Location = new Point(91, 188);
            txbTelefone.Name = "txbTelefone";
            txbTelefone.Size = new Size(305, 23);
            txbTelefone.TabIndex = 60;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.BackColor = Color.Transparent;
            lblTelefone.ForeColor = SystemColors.ControlLightLight;
            lblTelefone.Location = new Point(33, 191);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(52, 15);
            lblTelefone.TabIndex = 59;
            lblTelefone.Text = "Telefone";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.ForeColor = SystemColors.ControlLightLight;
            lblEstado.Location = new Point(23, 374);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 58;
            lblEstado.Text = "Estado";
            // 
            // txbCidade
            // 
            txbCidade.Location = new Point(67, 324);
            txbCidade.Name = "txbCidade";
            txbCidade.Size = new Size(203, 23);
            txbCidade.TabIndex = 57;
            // 
            // lblCidade
            // 
            lblCidade.AutoSize = true;
            lblCidade.BackColor = Color.Transparent;
            lblCidade.ForeColor = SystemColors.ControlLightLight;
            lblCidade.Location = new Point(23, 332);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(44, 15);
            lblCidade.TabIndex = 56;
            lblCidade.Text = "Cidade";
            // 
            // txbBairro
            // 
            txbBairro.Location = new Point(352, 445);
            txbBairro.Name = "txbBairro";
            txbBairro.Size = new Size(203, 23);
            txbBairro.TabIndex = 55;
            // 
            // lblBairro
            // 
            lblBairro.AutoSize = true;
            lblBairro.BackColor = Color.Transparent;
            lblBairro.ForeColor = SystemColors.ControlLightLight;
            lblBairro.Location = new Point(308, 453);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(38, 15);
            lblBairro.TabIndex = 54;
            lblBairro.Text = "Bairro";
            // 
            // txbNº
            // 
            txbNº.Location = new Point(335, 403);
            txbNº.Name = "txbNº";
            txbNº.Size = new Size(220, 23);
            txbNº.TabIndex = 53;
            // 
            // lblNº
            // 
            lblNº.AutoSize = true;
            lblNº.BackColor = Color.Transparent;
            lblNº.ForeColor = SystemColors.ControlLightLight;
            lblNº.Location = new Point(308, 411);
            lblNº.Name = "lblNº";
            lblNº.Size = new Size(21, 15);
            lblNº.TabIndex = 52;
            lblNº.Text = "Nº";
            // 
            // txbRuaAvenida
            // 
            txbRuaAvenida.Location = new Point(389, 366);
            txbRuaAvenida.Name = "txbRuaAvenida";
            txbRuaAvenida.Size = new Size(166, 23);
            txbRuaAvenida.TabIndex = 51;
            // 
            // lblRuaAvenida
            // 
            lblRuaAvenida.AutoSize = true;
            lblRuaAvenida.BackColor = Color.Transparent;
            lblRuaAvenida.ForeColor = SystemColors.ControlLightLight;
            lblRuaAvenida.Location = new Point(308, 374);
            lblRuaAvenida.Name = "lblRuaAvenida";
            lblRuaAvenida.Size = new Size(75, 15);
            lblRuaAvenida.TabIndex = 50;
            lblRuaAvenida.Text = "Rua/Avenida";
            // 
            // txbCEP
            // 
            txbCEP.Location = new Point(342, 324);
            txbCEP.Name = "txbCEP";
            txbCEP.Size = new Size(213, 23);
            txbCEP.TabIndex = 49;
            // 
            // lblCEP
            // 
            lblCEP.AutoSize = true;
            lblCEP.BackColor = Color.Transparent;
            lblCEP.ForeColor = SystemColors.ControlLightLight;
            lblCEP.Location = new Point(308, 332);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(28, 15);
            lblCEP.TabIndex = 48;
            lblCEP.Text = "CEP";
            // 
            // lblDataNascimento
            // 
            lblDataNascimento.AutoSize = true;
            lblDataNascimento.BackColor = Color.Transparent;
            lblDataNascimento.ForeColor = SystemColors.ControlLightLight;
            lblDataNascimento.Location = new Point(33, 160);
            lblDataNascimento.Name = "lblDataNascimento";
            lblDataNascimento.Size = new Size(34, 15);
            lblDataNascimento.TabIndex = 44;
            lblDataNascimento.Text = "CNPJ";
            // 
            // txbNome
            // 
            txbNome.Location = new Point(111, 117);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(285, 23);
            txbNome.TabIndex = 42;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.BackColor = Color.Transparent;
            lblCodigo.ForeColor = SystemColors.ControlLightLight;
            lblCodigo.Location = new Point(34, 86);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(126, 15);
            lblCodigo.TabIndex = 41;
            lblCodigo.Text = "Codigo do Fornecedor";
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.Location = new Point(640, 340);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(125, 44);
            btnCadastrar.TabIndex = 40;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            // 
            // txbCodigo
            // 
            txbCodigo.Location = new Point(168, 83);
            txbCodigo.Name = "txbCodigo";
            txbCodigo.Size = new Size(228, 23);
            txbCodigo.TabIndex = 39;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = Color.Transparent;
            lblNome.ForeColor = SystemColors.ControlLightLight;
            lblNome.Location = new Point(34, 125);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(71, 15);
            lblNome.TabIndex = 38;
            lblNome.Text = "Razão social";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(71, 152);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(336, 23);
            textBox1.TabIndex = 74;
            // 
            // txbComplemento
            // 
            txbComplemento.Location = new Point(111, 445);
            txbComplemento.Name = "txbComplemento";
            txbComplemento.Size = new Size(159, 23);
            txbComplemento.TabIndex = 76;
            // 
            // lblComplemento
            // 
            lblComplemento.AutoSize = true;
            lblComplemento.BackColor = Color.Transparent;
            lblComplemento.ForeColor = SystemColors.ControlLightLight;
            lblComplemento.Location = new Point(23, 453);
            lblComplemento.Name = "lblComplemento";
            lblComplemento.Size = new Size(84, 15);
            lblComplemento.TabIndex = 75;
            lblComplemento.Text = "Complemento";
            // 
            // CadFornecedor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.images__3_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(809, 494);
            Controls.Add(txbComplemento);
            Controls.Add(lblComplemento);
            Controls.Add(textBox1);
            Controls.Add(ptb);
            Controls.Add(cbbEstado);
            Controls.Add(txbPais);
            Controls.Add(lblPais);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpar);
            Controls.Add(lblCadastroFornecedor);
            Controls.Add(lblEndeço);
            Controls.Add(txbEmail);
            Controls.Add(lblEmail);
            Controls.Add(txbTelefone);
            Controls.Add(lblTelefone);
            Controls.Add(lblEstado);
            Controls.Add(txbCidade);
            Controls.Add(lblCidade);
            Controls.Add(txbBairro);
            Controls.Add(lblBairro);
            Controls.Add(txbNº);
            Controls.Add(lblNº);
            Controls.Add(txbRuaAvenida);
            Controls.Add(lblRuaAvenida);
            Controls.Add(txbCEP);
            Controls.Add(lblCEP);
            Controls.Add(lblDataNascimento);
            Controls.Add(txbNome);
            Controls.Add(lblCodigo);
            Controls.Add(btnCadastrar);
            Controls.Add(txbCodigo);
            Controls.Add(lblNome);
            Name = "CadFornecedor";
            Text = "CadFornecedor";
            ((System.ComponentModel.ISupportInitialize)ptb).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox ptb;
        private ComboBox cbbEstado;
        private TextBox txbPais;
        private Label lblPais;
        private Button btnCancelar;
        private Button btnLimpar;
        private Label lblCadastroFornecedor;
        private Label lblEndeço;
        private TextBox txbEmail;
        private Label lblEmail;
        private TextBox txbTelefone;
        private Label lblTelefone;
        private Label lblEstado;
        private TextBox txbCidade;
        private Label lblCidade;
        private TextBox txbBairro;
        private Label lblBairro;
        private TextBox txbNº;
        private Label lblNº;
        private TextBox txbRuaAvenida;
        private Label lblRuaAvenida;
        private TextBox txbCEP;
        private Label lblCEP;
        private Label lblDataNascimento;
        private TextBox txbNome;
        private Label lblCodigo;
        private Button btnCadastrar;
        private TextBox txbCodigo;
        private Label lblNome;
        private TextBox textBox1;
        private TextBox txbComplemento;
        private Label lblComplemento;
    }
}