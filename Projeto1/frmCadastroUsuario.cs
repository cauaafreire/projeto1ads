using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Projeto1
{
    public partial class frmCadastroUsuario : Form
    {
        // instanciando a string de conexao 
        Conexao con = new Conexao();
        public frmCadastroUsuario()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (txtCadUsuario.Text == "" && txtCadSenha.Text == "")
            {
                MessageBox.Show("os campos nao podem estar vazios");
                txtCadUsuario.Focus();
            }
            else
            {
                try
                {
                    string sql = " insert into tbLogin(usuario,senha)values(@user,@senha)";
                    MySqlCommand cmd = new MySqlCommand(sql, con.ConnectarBD());
                    cmd.Parameters.Add("@user", MySqlDbType.VarChar).Value = txtCadUsuario.Text;
                    cmd.Parameters.Add("@senha", MySqlDbType.VarChar).Value = txtCadSenha.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Dados cadastrados com sucesso");
                    con.DesConnectarBD();

                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message);
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            this.Hide();
            menu.Show();
        }

        private void frmCadastroUsuario_Load(object sender, EventArgs e)
        {

        }
    }
}
