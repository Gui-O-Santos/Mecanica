namespace SistemaMecanica_GOS
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();



        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
        //Parte baseada do codigo do projeto antigo
            //Verificação do txbLogin
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                //Mensagem enviada
                MessageBox.Show("Digite o seu login");

                //Limpar o campo 
                txtLogin.Clear();

                //Focar no erro
                txtLogin.Focus();

                //Parar execução
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {

                //Mensagem enviada
                MessageBox.Show("Digite a sua senha");

                //Limpar o campo 
                txtSenha.Clear();

                //Focar no erro
                txtLogin.Focus();

                //Parar execução
                return;
            }
            else
            {
            //Parte Nova
                if (txtLogin.Text == "Jailson" && txtSenha.Text=="Mendes") { 
                //Esconder a tela de login
                this.Hide();

                //Iniciar nova tela
                frmTelaInicial dashboard = new frmTelaInicial();
                dashboard.Show();
                }
                else
                {
                    MessageBox.Show("Login ou Senha incorreto!");
                }
            }
        }
    }
}
