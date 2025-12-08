using SistemaGestaoDeProdutos.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestaoDeProdutos.dao
{
    internal class ProdutoDAO
    {
        public void Cadastrar(Produtos produtos)
        {
            try
            {
                string sql = "INSERT INTO produtos (nomeProduto, marca, codigo, dataValidade," +
                    "categoria, precoVenda, estoque, descricao) VALUES" +
                "(@nomeProduto, @marca, @codigo, @dataValidade, @categoria," +
                "@precoVenda, @estoque, @descricao)";


                MySqlCommand comando = new MySqlCommand(sql, Conexao.Conectar());                

                comando.Parameters.AddWithValue("nomeProduto", produtos.nomeProduto);
                comando.Parameters.AddWithValue("marca", produtos.marca);
                comando.Parameters.AddWithValue("codigo", produtos.codigo);
                comando.Parameters.AddWithValue("dataValidade", produtos.dataValidade);
                //comando.Parameters.Add("@dataValidade", MySqlDbType.Date).Value = produtos.dataValidade.ToDateTime(DateTime.MinValue);
                comando.Parameters.AddWithValue("categoria", produtos.categoria);
                comando.Parameters.AddWithValue("precoVenda", produtos.precoVenda);
                comando.Parameters.AddWithValue("estoque", produtos.qtdEstoque);
                comando.Parameters.AddWithValue("descricao", produtos.descricao);

                comando.ExecuteNonQuery();
                Conexao.FecharConexao();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao conectar com o banco de dados: " + ex.Message);
            }
        }
        public void Atualizar(Produtos produtos)
        {
            try
            {
                string sql = "UPDATE produtos SET nomeProduto = @nomeProduto, marca = @marca, codigo = @codigo, dataValidade = @dataValidade," +
                    "cartegoria = @peso, precoVenda = @precoVenda, qtdestoque = @qtdestoque, descricao = @descricao" +
                    "WHERE idProdutos = @idProdutos;";

                MySqlCommand comando = new MySqlCommand(sql, Conexao.Conectar());

                comando.Parameters.AddWithValue("nomeProduto", produtos.nomeProduto);
                comando.Parameters.AddWithValue("marca", produtos.marca);
                comando.Parameters.AddWithValue("codigo", produtos.codigo);
                comando.Parameters.AddWithValue("dataValidade", produtos.dataValidade);
                comando.Parameters.AddWithValue("categoria", produtos.categoria);
                comando.Parameters.AddWithValue("precoVenda", produtos.precoVenda);
                comando.Parameters.AddWithValue("estoque", produtos.qtdEstoque);
                comando.Parameters.AddWithValue("descricao", produtos.descricao);
                comando.Parameters.AddWithValue("idProdutos", produtos.idProduto);

                comando.ExecuteNonQuery();
                Conexao.FecharConexao();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao conectar com o banco de dados: " + ex.Message);
            }
        }
        public DataTable ListarProdutos()
        {
            DataTable dt = new DataTable();

            try
            {
                string select = "SELECT * FROM produtos ORDER BY nomeProduto";

                MySqlCommand comando = new MySqlCommand(select, Conexao.Conectar());
                MySqlDataAdapter da = new MySqlDataAdapter(comando);

                da.Fill(dt);


                Conexao.FecharConexao();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao conectar com o banco de dados: " + ex.Message);

            }
            
            return dt;
        }
        public void ExcluirProduto(string nomeProduto)
        {
            try
            {
                string sql = "DELETE FROM produtos WHERE nomeProduto = @nomeProduto";

                MySqlCommand comando = new MySqlCommand(sql, Conexao.Conectar());
                comando.Parameters.AddWithValue("@nomeProduto", nomeProduto);

                comando.ExecuteNonQuery();
                Conexao.FecharConexao();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao conectar ao banco de dados " + ex.Message);
            }
        }
    }
}
