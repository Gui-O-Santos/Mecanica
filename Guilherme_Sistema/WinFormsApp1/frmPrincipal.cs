using System;
using System.Windows.Forms;
using System.Globalization;

namespace WinFormsApp1
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal(string nome)
        {

            InitializeComponent();

            lblBemVindo.Text = "Bem Vindo " + nome;


            timer1.Interval = 1000;

            timer1.Tick += timer1_Tick;

            AtualizarDataHora();

            timer1.Start();
        }

        private void AtualizarDataHora()
        {
            DateTime agora = DateTime.Now;

            lblData.Text = agora.ToString(
                "dddd, dd 'de' MMMM 'de' yyyy",
                new CultureInfo("pt-BR")
            );

            lblHora.Text = agora.ToString("HH:mm:ss");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            AtualizarDataHora();
        }
    }
}