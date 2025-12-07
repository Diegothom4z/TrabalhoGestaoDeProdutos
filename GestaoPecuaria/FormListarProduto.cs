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
    public partial class FormListarProduto: Form
    {
        public FormListarProduto()
        {
            InitializeComponent();
        }

        private void btListar_Click(object sender, EventArgs e)
        {
            try
            {
                ProdutoDAO dao = new ProdutoDAO();


                dgvListarProdutos.DataSource = dao.ListarProdutos();
                dgvListarProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar produtos: " + ex.Message);
            }
        }
    }
}
