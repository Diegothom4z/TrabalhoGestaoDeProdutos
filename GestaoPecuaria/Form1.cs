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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //forms cadastro de novo produto
        private void btCadastrarProduto_Click(object sender, EventArgs e)
        {
            FormCadastrarProduto form = new FormCadastrarProduto();
            form.ShowDialog();
        }

        //forms atualizar produto
        private void btAtualizarProduto_Click(object sender, EventArgs e)
        {
            FormAtualizarProduto form = new FormAtualizarProduto();
            form.ShowDialog();
        }

        //forms atualizar produto
        private void btListarProduto_Click(object sender, EventArgs e)
        {
            FormListarProduto form = new FormListarProduto();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormExcluirProduto form = new FormExcluirProduto();
            form.ShowDialog();
        }

        //forms remover produto
        private void btExcluirProduto_Click(object sender, EventArgs e)
        {
            FormExcluirProduto form = new FormExcluirProduto();
            form.ShowDialog();
        }
    }
}
