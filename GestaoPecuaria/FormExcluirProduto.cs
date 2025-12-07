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

                string nomeProduto = txtNomeProduto.Text;
                dao.ExcluirProduto(nomeProduto);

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
