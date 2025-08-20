using System;
using System.Windows.Forms;

namespace Projeto1
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmCadastroUsuario cadastrar = new frmCadastroUsuario();
            this.Hide();
            cadastrar.Show();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {

        }
    }
}
