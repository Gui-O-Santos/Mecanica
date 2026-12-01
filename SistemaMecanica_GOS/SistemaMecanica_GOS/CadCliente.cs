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
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void CadCliente_Load(object sender, EventArgs e)
        {

        }

        private void lblEndeço_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            //Esconder a tela de inicial
            this.Hide();

            //Iniciar nova tela
            frmTelaInicial dashboard = new frmTelaInicial();
            dashboard.Show();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txbNome.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo nome é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbNome.Clear();

                //Focar no erro
                txbNome.Focus();

                //Parar execução
                return;
            }

            if (string.IsNullOrWhiteSpace(txbTelefone.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo Telefone é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbTelefone.Clear();

                //Focar no erro
                txbTelefone.Focus();

                //Parar execução
                return;
            }
            if (string.IsNullOrWhiteSpace(txbEmail.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo Emal é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbEmail.Clear();

                //Focar no erro
                txbEmail.Focus();

                //Parar execução
                return;
            }
            if (string.IsNullOrWhiteSpace(txbCEP.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo CEP do obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbCEP.Clear();

                //Focar no erro
                txbCEP.Focus();

                //Parar execução
                return;
            }
            if (string.IsNullOrWhiteSpace(txbRuaAvenida.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo Rua/Avenida é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbRuaAvenida.Clear();

                //Focar no erro
                txbRuaAvenida.Focus();

                //Parar execução
                return;
            }
            if (string.IsNullOrWhiteSpace(txbNº.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo  Nº é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbNº.Clear();

                //Focar no erro
                txbNº.Focus();

                //Parar execução
                return;
            }
            if (string.IsNullOrWhiteSpace(txbBairro.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo  Bairro é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbBairro.Clear();

                //Focar no erro
                txbBairro.Focus();

                //Parar execução
                return;
            }
            if (string.IsNullOrWhiteSpace(txbCidade.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo Cidade é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbCidade.Clear();

                //Focar no erro
                txbCidade.Focus();

                //Parar execução
                return;
            }
            if (cbbEstado.SelectedIndex==-1||string.IsNullOrWhiteSpace(cbbEstado.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo Estado é obrigatório!!!","Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 

                //Focar no erro
                cbbEstado.Focus();

                //Parar execução
                return;
            }
            if (string.IsNullOrWhiteSpace(txbPais.Text))
            {
                //Mensagem enviada
                MessageBox.Show("O campo Pais é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo 
                txbPais.Clear();

                //Focar no erro
                txbPais.Focus();

                //Parar execução
                return;
            }
            //Ter pelo menos uma opção selecionada
            if (!rdbMasculino.Checked && !rdbFeminino.Checked&& !rdbOutro.Checked&& !rdbPrefiroNãoInformar.Checked){
                MessageBox.Show("O campo genero é obrigatório!!!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }
        }
    }
}
