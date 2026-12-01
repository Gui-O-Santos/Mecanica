namespace SistemaMecanica_GOS
{
    partial class CadCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadCliente));
            lblNome = new Label();
            txbCodigo = new TextBox();
            btnCadastrar = new Button();
            lblCodigo = new Label();
            txbNome = new TextBox();
            dtpDataNascimento = new DateTimePicker();
            lblDataNascimento = new Label();
            rdbMasculino = new RadioButton();
            rdbFeminino = new RadioButton();
            lblGenero = new Label();
            txbCEP = new TextBox();
            lblCEP = new Label();
            txbRuaAvenida = new TextBox();
            lblRuaAvenida = new Label();
            txbNº = new TextBox();
            lblNº = new Label();
            txbBairro = new TextBox();
            lblBairro = new Label();
            txbCidade = new TextBox();
            lblCidade = new Label();
            lblEstado = new Label();
            txbTelefone = new TextBox();
            lblTelefone = new Label();
            txbEmail = new TextBox();
            lblEmail = new Label();
            lblEndeço = new Label();
            lblCadastroCliente = new Label();
            rdbOutro = new RadioButton();
            rdbPrefiroNãoInformar = new RadioButton();
            txbOutro = new TextBox();
            btnLimpar = new Button();
            btnCancelar = new Button();
            txbPais = new TextBox();
            lblPais = new Label();
            cbbEstado = new ComboBox();
            ptb = new PictureBox();
            txbComplemento = new TextBox();
            lblComplemento = new Label();
            ((System.ComponentModel.ISupportInitialize)ptb).BeginInit();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = Color.Transparent;
            lblNome.ForeColor = SystemColors.ControlLightLight;
            lblNome.Location = new Point(34, 149);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome";
            // 
            // txbCodigo
            // 
            txbCodigo.Location = new Point(86, 107);
            txbCodigo.Name = "txbCodigo";
            txbCodigo.Size = new Size(310, 23);
            txbCodigo.TabIndex = 1;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.Location = new Point(29, 445);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(125, 44);
            btnCadastrar.TabIndex = 2;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.BackColor = Color.Transparent;
            lblCodigo.ForeColor = SystemColors.ControlLightLight;
            lblCodigo.Location = new Point(34, 110);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(46, 15);
            lblCodigo.TabIndex = 3;
            lblCodigo.Text = "Codigo";
            // 
            // txbNome
            // 
            txbNome.Location = new Point(80, 141);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(316, 23);
            txbNome.TabIndex = 4;
            // 
            // dtpDataNascimento
            // 
            dtpDataNascimento.Location = new Point(153, 178);
            dtpDataNascimento.Name = "dtpDataNascimento";
            dtpDataNascimento.Size = new Size(243, 23);
            dtpDataNascimento.TabIndex = 5;
            // 
            // lblDataNascimento
            // 
            lblDataNascimento.AutoSize = true;
            lblDataNascimento.BackColor = Color.Transparent;
            lblDataNascimento.ForeColor = SystemColors.ControlLightLight;
            lblDataNascimento.Location = new Point(33, 184);
            lblDataNascimento.Name = "lblDataNascimento";
            lblDataNascimento.Size = new Size(114, 15);
            lblDataNascimento.TabIndex = 6;
            lblDataNascimento.Text = "Data de Nascimento";
            // 
            // rdbMasculino
            // 
            rdbMasculino.AutoSize = true;
            rdbMasculino.BackColor = Color.Transparent;
            rdbMasculino.ForeColor = SystemColors.ControlLight;
            rdbMasculino.Location = new Point(71, 329);
            rdbMasculino.Name = "rdbMasculino";
            rdbMasculino.Size = new Size(80, 19);
            rdbMasculino.TabIndex = 7;
            rdbMasculino.TabStop = true;
            rdbMasculino.Text = "Masculino";
            rdbMasculino.UseVisualStyleBackColor = false;
            // 
            // rdbFeminino
            // 
            rdbFeminino.AutoSize = true;
            rdbFeminino.BackColor = Color.Transparent;
            rdbFeminino.ForeColor = SystemColors.ControlLight;
            rdbFeminino.Location = new Point(74, 371);
            rdbFeminino.Name = "rdbFeminino";
            rdbFeminino.Size = new Size(75, 19);
            rdbFeminino.TabIndex = 8;
            rdbFeminino.TabStop = true;
            rdbFeminino.Text = "Feminino";
            rdbFeminino.UseVisualStyleBackColor = false;
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.BackColor = Color.Transparent;
            lblGenero.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGenero.ForeColor = SystemColors.ControlLightLight;
            lblGenero.Location = new Point(60, 284);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(65, 21);
            lblGenero.TabIndex = 9;
            lblGenero.Text = "Gênero";
            // 
            // txbCEP
            // 
            txbCEP.Location = new Point(534, 204);
            txbCEP.Name = "txbCEP";
            txbCEP.Size = new Size(254, 23);
            txbCEP.TabIndex = 11;
            // 
            // lblCEP
            // 
            lblCEP.AutoSize = true;
            lblCEP.BackColor = Color.Transparent;
            lblCEP.ForeColor = SystemColors.ControlLightLight;
            lblCEP.Location = new Point(500, 212);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(28, 15);
            lblCEP.TabIndex = 10;
            lblCEP.Text = "CEP";
            // 
            // txbRuaAvenida
            // 
            txbRuaAvenida.Location = new Point(581, 247);
            txbRuaAvenida.Name = "txbRuaAvenida";
            txbRuaAvenida.Size = new Size(207, 23);
            txbRuaAvenida.TabIndex = 13;
            // 
            // lblRuaAvenida
            // 
            lblRuaAvenida.AutoSize = true;
            lblRuaAvenida.BackColor = Color.Transparent;
            lblRuaAvenida.ForeColor = SystemColors.ControlLightLight;
            lblRuaAvenida.Location = new Point(500, 255);
            lblRuaAvenida.Name = "lblRuaAvenida";
            lblRuaAvenida.Size = new Size(75, 15);
            lblRuaAvenida.TabIndex = 12;
            lblRuaAvenida.Text = "Rua/Avenida";
            // 
            // txbNº
            // 
            txbNº.Location = new Point(527, 286);
            txbNº.Name = "txbNº";
            txbNº.Size = new Size(29, 23);
            txbNº.TabIndex = 15;
            // 
            // lblNº
            // 
            lblNº.AutoSize = true;
            lblNº.BackColor = Color.Transparent;
            lblNº.ForeColor = SystemColors.ControlLightLight;
            lblNº.Location = new Point(500, 294);
            lblNº.Name = "lblNº";
            lblNº.Size = new Size(21, 15);
            lblNº.TabIndex = 14;
            lblNº.Text = "Nº";
            // 
            // txbBairro
            // 
            txbBairro.Location = new Point(544, 333);
            txbBairro.Name = "txbBairro";
            txbBairro.Size = new Size(244, 23);
            txbBairro.TabIndex = 17;
            // 
            // lblBairro
            // 
            lblBairro.AutoSize = true;
            lblBairro.BackColor = Color.Transparent;
            lblBairro.ForeColor = SystemColors.ControlLightLight;
            lblBairro.Location = new Point(500, 341);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(38, 15);
            lblBairro.TabIndex = 16;
            lblBairro.Text = "Bairro";
            // 
            // txbCidade
            // 
            txbCidade.Location = new Point(544, 377);
            txbCidade.Name = "txbCidade";
            txbCidade.Size = new Size(244, 23);
            txbCidade.TabIndex = 19;
            // 
            // lblCidade
            // 
            lblCidade.AutoSize = true;
            lblCidade.BackColor = Color.Transparent;
            lblCidade.ForeColor = SystemColors.ControlLightLight;
            lblCidade.Location = new Point(500, 385);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(44, 15);
            lblCidade.TabIndex = 18;
            lblCidade.Text = "Cidade";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.ForeColor = SystemColors.ControlLightLight;
            lblEstado.Location = new Point(500, 427);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 20;
            lblEstado.Text = "Estado";
            // 
            // txbTelefone
            // 
            txbTelefone.Location = new Point(91, 212);
            txbTelefone.Name = "txbTelefone";
            txbTelefone.Size = new Size(305, 23);
            txbTelefone.TabIndex = 23;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.BackColor = Color.Transparent;
            lblTelefone.ForeColor = SystemColors.ControlLightLight;
            lblTelefone.Location = new Point(33, 215);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(52, 15);
            lblTelefone.TabIndex = 22;
            lblTelefone.Text = "Telefone";
            // 
            // txbEmail
            // 
            txbEmail.Location = new Point(80, 244);
            txbEmail.Name = "txbEmail";
            txbEmail.Size = new Size(316, 23);
            txbEmail.TabIndex = 25;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.ForeColor = SystemColors.ControlLightLight;
            lblEmail.Location = new Point(33, 244);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(41, 15);
            lblEmail.TabIndex = 24;
            lblEmail.Text = "E-mail";
            // 
            // lblEndeço
            // 
            lblEndeço.AutoSize = true;
            lblEndeço.BackColor = Color.Transparent;
            lblEndeço.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndeço.ForeColor = SystemColors.ControlLightLight;
            lblEndeço.Location = new Point(615, 171);
            lblEndeço.Name = "lblEndeço";
            lblEndeço.Size = new Size(95, 25);
            lblEndeço.TabIndex = 27;
            lblEndeço.Text = "Endereço";
            lblEndeço.Click += lblEndeço_Click;
            // 
            // lblCadastroCliente
            // 
            lblCadastroCliente.AutoSize = true;
            lblCadastroCliente.BackColor = Color.Transparent;
            lblCadastroCliente.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastroCliente.ForeColor = SystemColors.ControlLightLight;
            lblCadastroCliente.Location = new Point(12, 9);
            lblCadastroCliente.Name = "lblCadastroCliente";
            lblCadastroCliente.Size = new Size(468, 65);
            lblCadastroCliente.TabIndex = 28;
            lblCadastroCliente.Text = "Cadastro de Cliente";
            // 
            // rdbOutro
            // 
            rdbOutro.AutoSize = true;
            rdbOutro.BackColor = Color.Transparent;
            rdbOutro.ForeColor = SystemColors.ControlLight;
            rdbOutro.Location = new Point(212, 368);
            rdbOutro.Name = "rdbOutro";
            rdbOutro.Size = new Size(56, 19);
            rdbOutro.TabIndex = 30;
            rdbOutro.TabStop = true;
            rdbOutro.Text = "Outro";
            rdbOutro.UseVisualStyleBackColor = false;
            // 
            // rdbPrefiroNãoInformar
            // 
            rdbPrefiroNãoInformar.AutoSize = true;
            rdbPrefiroNãoInformar.BackColor = Color.Transparent;
            rdbPrefiroNãoInformar.ForeColor = SystemColors.ControlLightLight;
            rdbPrefiroNãoInformar.Location = new Point(209, 326);
            rdbPrefiroNãoInformar.Name = "rdbPrefiroNãoInformar";
            rdbPrefiroNãoInformar.Size = new Size(132, 19);
            rdbPrefiroNãoInformar.TabIndex = 29;
            rdbPrefiroNãoInformar.TabStop = true;
            rdbPrefiroNãoInformar.Text = "Prefiro não informar";
            rdbPrefiroNãoInformar.UseVisualStyleBackColor = false;
            // 
            // txbOutro
            // 
            txbOutro.Location = new Point(274, 367);
            txbOutro.Name = "txbOutro";
            txbOutro.Size = new Size(100, 23);
            txbOutro.TabIndex = 31;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(189, 445);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(125, 44);
            btnLimpar.TabIndex = 32;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(355, 445);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(125, 44);
            btnCancelar.TabIndex = 33;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txbPais
            // 
            txbPais.Location = new Point(548, 461);
            txbPais.Name = "txbPais";
            txbPais.Size = new Size(240, 23);
            txbPais.TabIndex = 35;
            // 
            // lblPais
            // 
            lblPais.AutoSize = true;
            lblPais.BackColor = Color.Transparent;
            lblPais.ForeColor = SystemColors.ControlLightLight;
            lblPais.Location = new Point(500, 469);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(28, 15);
            lblPais.TabIndex = 34;
            lblPais.Text = "Pais";
            // 
            // cbbEstado
            // 
            cbbEstado.FormattingEnabled = true;
            cbbEstado.Items.AddRange(new object[] { "Acre", "Alagoas", "Amapá", "Amazonas", "Bahia", "Ceará", "Distrito Federal", "Espírito Santo", "Goiás", "Maranhão", "Mato Grosso", "Mato Grosso do Sul", "Minas Gerais", "Pará", "Paraíba", "Paraná", "Pernambuco", "Piauí", "Rio de Janeiro", "Rio Grande do Norte", "Rio Grande do Sul", "Rondônia", "Roraima", "Santa Catarina", "São Paulo", "Sergipe", "Tocantins" });
            cbbEstado.Location = new Point(548, 419);
            cbbEstado.Name = "cbbEstado";
            cbbEstado.Size = new Size(240, 23);
            cbbEstado.TabIndex = 36;
            // 
            // ptb
            // 
            ptb.BackgroundImage = (Image)resources.GetObject("ptb.BackgroundImage");
            ptb.BackgroundImageLayout = ImageLayout.Stretch;
            ptb.InitialImage = null;
            ptb.Location = new Point(525, 12);
            ptb.Name = "ptb";
            ptb.Size = new Size(263, 152);
            ptb.TabIndex = 37;
            ptb.TabStop = false;
            // 
            // txbComplemento
            // 
            txbComplemento.Location = new Point(642, 286);
            txbComplemento.Name = "txbComplemento";
            txbComplemento.Size = new Size(146, 23);
            txbComplemento.TabIndex = 39;
            // 
            // lblComplemento
            // 
            lblComplemento.AutoSize = true;
            lblComplemento.BackColor = Color.Transparent;
            lblComplemento.ForeColor = SystemColors.ControlLightLight;
            lblComplemento.Location = new Point(560, 294);
            lblComplemento.Name = "lblComplemento";
            lblComplemento.Size = new Size(84, 15);
            lblComplemento.TabIndex = 38;
            lblComplemento.Text = "Complemento";
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 511);
            Controls.Add(txbComplemento);
            Controls.Add(lblComplemento);
            Controls.Add(ptb);
            Controls.Add(cbbEstado);
            Controls.Add(txbPais);
            Controls.Add(lblPais);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpar);
            Controls.Add(txbOutro);
            Controls.Add(rdbOutro);
            Controls.Add(rdbPrefiroNãoInformar);
            Controls.Add(lblCadastroCliente);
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
            Controls.Add(lblGenero);
            Controls.Add(rdbFeminino);
            Controls.Add(rdbMasculino);
            Controls.Add(lblDataNascimento);
            Controls.Add(dtpDataNascimento);
            Controls.Add(txbNome);
            Controls.Add(lblCodigo);
            Controls.Add(btnCadastrar);
            Controls.Add(txbCodigo);
            Controls.Add(lblNome);
            Name = "CadCliente";
            Text = "frmCadastroCliente";
            Load += CadCliente_Load;
            ((System.ComponentModel.ISupportInitialize)ptb).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private TextBox txbCodigo;
        private Button btnCadastrar;
        private Label lblCodigo;
        private TextBox txbNome;
        private DateTimePicker dtpDataNascimento;
        private Label lblDataNascimento;
        private RadioButton rdbMasculino;
        private RadioButton rdbFeminino;
        private Label lblGenero;
        private TextBox txbCEP;
        private Label lblCEP;
        private TextBox txbRuaAvenida;
        private Label lblRuaAvenida;
        private TextBox txbNº;
        private Label lblNº;
        private TextBox txbBairro;
        private Label lblBairro;
        private TextBox txbCidade;
        private Label lblCidade;
        private Label lblEstado;
        private TextBox txbTelefone;
        private Label lblTelefone;
        private TextBox txbEmail;
        private Label lblEmail;
        private Label lblEndeço;
        private Label lblCadastroCliente;
        private RadioButton rdbOutro;
        private RadioButton rdbPrefiroNãoInformar;
        private TextBox txbOutro;
        private Button btnLimpar;
        private Button btnCancelar;
        private TextBox txbPais;
        private Label lblPais;
        private ComboBox cbbEstado;
        private PictureBox ptb;
        private TextBox txbComplemento;
        private Label lblComplemento;
    }
}