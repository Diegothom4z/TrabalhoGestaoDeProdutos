using SistemaGestaoDeProdutos.dao;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestaoPecuaria
{
    public partial class FormExcluirProduto: Form
    {
        public FormExcluirProduto()
        {
            InitializeComponent();
        }

        private void btExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                ProdutoDAO dao = new ProdutoDAO();

                //nome do produto
                string nomeProduto = txtNomeProduto.Text;
                dao.ExcluirProdutoNome(nomeProduto);
                //codigo do produto
                string codigo = txtNomeProduto.Text;
                dao.ExcluirProdutoCodigo(codigo);

                txtNomeProduto.Clear();

                MessageBox.Show("Produto removido com sucesso!", "Remover Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Erro ao excluir animal: " + ex.Message);
            }
        }
    }
}
