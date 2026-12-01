namespace WinFormsApp1
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txbUser.Text=="Admin") {
                if (txbSenha.Text == "123456")
                {
                    this.Hide();
                    frmPrincipal principal = new frmPrincipal(txbUser.Text);
                    principal.Show();
                }
                else {
                    MessageBox.Show("Senha Incorreta", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Usuario Incorreto", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
