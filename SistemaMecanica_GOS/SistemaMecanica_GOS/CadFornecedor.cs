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
    public partial class CadFornecedor : Form
    {
        public CadFornecedor()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            //Esconder a tela de inicial
            this.Hide();

            //Iniciar nova tela
            frmTelaInicial dashboard = new frmTelaInicial();
            dashboard.Show();
        }
    }
}
