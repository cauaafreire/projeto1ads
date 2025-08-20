using MySql.Data.MySqlClient;
using System;

namespace Projeto1
{
    class Conexao
    {
        // instancia é o ato de apelidar algo.
        MySqlConnection con = new MySqlConnection("Data Source=localhost;Initial Catalog=BDProjeto;user=root;pwd=12345678");

        //cria uma variavel estatica chamada msg, onde ela continua, e so muda apenas o valor
        public static string msg;
        public MySqlConnection ConnectarBD()
        {
            //try e cat sao tratamento de erros 
            try
            {
                //abre o banco de dados
                con.Open();

            }
            catch (Exception erro)
            {
                //exibe uma mensagem que aconteceu um erro ao se conectar
                msg = "Ocorreu um erro ao se conectar" + erro.Message;
            }
            return con;
        }

        public MySqlConnection DesConnectarBD()
        {
            try
            {
                // fecha o banco de dados
                con.Close();

            }
            catch (Exception erro)
            {
                //exibe uma mensagem que aconteceu um erro ao se desconectar
                msg = "Ocorreu um erro ao se desconectar" + erro.Message;
            }
            //retorna para a instancia con
            return con;
        }
    }
}
