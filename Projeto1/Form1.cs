using System;
using System.CodeDom;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Projeto1
{
    public partial class frmLogin : Form
    {
        // instanciando a string de conexao 
        Conexao con = new Conexao();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "" && txtSenha.Text == "" )
            {
                MessageBox.Show("Usuario e senha inválido!");
            }
            try
            {
                // cria uma string eque pega os esta na taela tbLogin e traz para o viz studio
                string sql = "select * from tbLogin where usuario=@user and senha = @senha ";
                // cria uma instancia para mysqlcommands com o nome de cmd, e traz a sring sql para se conectar o banco de dados e executar oq esta na string
                MySqlCommand cmd = new MySqlCommand(sql, con.ConnectarBD());
                // adiciona um parametro com que traga as informaçoes do vs sudio para o banco de dados 
                cmd.Parameters.Add("@user", MySqlDbType.VarChar).Value = txtUsuario.Text;
                cmd.Parameters.Add("@senha", MySqlDbType.VarChar).Value = txtSenha.Text;
                MySqlDataReader dados;
                dados = cmd.ExecuteReader();


                if (dados.HasRows)
                {
                    MessageBox.Show("Seja bem-vindo ao sistema");
                    frmMenu menu = new frmMenu();
                    this.Hide();
                    menu.Show();
                }
                else
                {
                    txtUsuario.Clear();
                    txtSenha.Clear();
                    txtUsuario.Focus();
                }

            } catch (Exception error)
            {

                MessageBox.Show(error.Message);
            }

            // desconecta do banco de dados 
            finally
            {
                con.DesConnectarBD();
            }

        }
    }
}
