using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_GOS
{
    public partial class frmTelaInicial : Form
    {
        public frmTelaInicial()
        {
            InitializeComponent();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Esconder a tela de inicial
            this.Hide();

            //Iniciar nova tela
            CadCliente dashboard = new CadCliente();
            dashboard.Show();
        }

        private void fornecedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Esconder a tela de inicial
            this.Hide();

            //Iniciar nova tela
            CadFornecedor dashboard = new CadFornecedor();
            dashboard.Show();
        }
    }
}
