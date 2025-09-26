using MySql.Data.MySqlClient;       //conexao com o banco de dados
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace cadastro_de_vendedores
{
    public partial class CadastroVendedores : Form
    {
        public CadastroVendedores()
        {
            InitializeComponent();
        }
        
        private void textBoxNomeVendedor_TextChanged(object sender, EventArgs e)
        {
               
        }
        //funcao de conexao de banco de dados
        public void conexaoBanco()
        {
            //MySqlConnection conn = null;
            //try
            //{
            //    connection = new MySqlConnection(conexao)
            //}
            //string conn = "server=localhost;user id=root;passaword=;database=db_clientes";

        }
        private void buttonEnviarCad_Click(object sender, EventArgs e)
        {
            // Crie variáveis para armazenar o conteúdo dos campos de texto
            string nome = textBoxNomeVendedor.Text.Trim();
            string telefone = textBoxTelefoneVendedor.Text.Trim();

            // Variável para armazenar as mensagens de erro
            string mensagemErro = "";

            // Validação do nome
            if (string.IsNullOrWhiteSpace(nome))
            {
                mensagemErro += "O campo Nome é obrigatório.\n";
            }

            // Validação do telefone
            // Remove todos os caracteres não numéricos para a validação
            string telefoneLimpo = new string(telefone.Where(char.IsDigit).ToArray());

            // Expressão regular para telefone brasileiro (DDD com 2 a 3 dígitos e número com 8 ou 9)
            string padraoTelefone = @"^\d{10,11}$";

            if (string.IsNullOrWhiteSpace(telefone))
            {
                mensagemErro += "O campo Telefone é obrigatório.\n";
            }
            else if (!Regex.IsMatch(telefoneLimpo, padraoTelefone))
            {
                mensagemErro += "O número de telefone inserido é inválido.\n";
            }

            // 3. Exibição dos resultados
            if (string.IsNullOrEmpty(mensagemErro))
            {
                // Se não houver erros, exibe uma mensagem de sucesso
                MessageBox.Show("Dados validados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Se houver erros, exibe a mensagem de erro
                MessageBox.Show(mensagemErro, "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //conexao com meu banco de dados


            string conexaoBanco = "server=localhost;user id=root;passaword=;database=db_clientes";      //conexxao local

            using (MySqlConnection conexao = new MySqlConnection(conexaoBanco))
            {
                try
                {
                    conexao.Open();
                    string query = "INSERT INTO ########## (nome, telefone) VALUES (@nome, @telefone)";

                    MySqlCommand cmd = new MySqlCommand(query, conexao);    //variavel declarada encima
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@telefone", telefone);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Vendedor cadastrado com sucesso");      //mensagem de sucesso
                    textBoxNomeVendedor.Clear();    //limpa os 'textBox' preenchidos
                    textBoxTelefoneVendedor.Clear();

                    textBoxNomeVendedor.Focus();    //Aponta o cursor para ele depois de limpar tudo

                    conexao.Close();    //fecha o banco de dados
                }
                //messagem de erro (caso a conexao falhar)
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao enviar os dados, erro de conexão de banco de dados" + ex.Message);
                }


            }

            //string query = "INSERT INTO tb_ (, ) VALUES (@, @)";










        }
    }
}
