using SistemaGestaoDeProdutos;
using SistemaGestaoDeProdutos.dao;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestaoPecuaria
{
    public partial class FormCadastrarProduto : Form
    {
        public FormCadastrarProduto()
        {
            InitializeComponent();
        }

        private void btCadastrarAnimal2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!txtNomeProduto.Text.Equals("") && !txtCodigoProduto.Text.Equals("") && !textMarcaProduto.Text.Equals(""))
                {
                    Produtos a = new Produtos();
                    string nomeProduto = txtNomeProduto.Text;
                    a.NomeProduto(nomeProduto);
                    string marca = textMarcaProduto.Text;
                    a.Marca(marca);
                    string codigo = txtCodigoProduto.Text;
                    a.Codigo(codigo);
                    DateTime dataValidade;
                    if (!DateTime.TryParseExact(textDataValidade.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dataValidade))
                    {
                        MessageBox.Show("Data de validade inválida! Use o formato dd/MM/yyyy.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textDataValidade.Clear();
                        textDataValidade.Focus();
                        return;
                    }

                    string categoria = txtCategoriaProduto.Text;
                    a.Categoria(categoria);

                    double precoVenda = Convert.ToDouble(txtPrecoProduto.Text);
                    a.PrecoVenda(precoVenda);

                    double qtdEstoque = Convert.ToDouble(txtQtdEstoque.Text);
                    a.QtdEstoque(qtdEstoque);

                    string descricao = txtDescricao.Text;
                    a.Descricao(descricao);

                    bool nao = a.ConfirmarDados();

                    if (!nao)
                    {
                        MessageBox.Show("Verifique todos as informações.", "Alterar Informações", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    MessageBox.Show("Produto cadastrado com sucesso!", "Cadastrar Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtNomeProduto.Clear();
                    textMarcaProduto.Clear();
                    txtCodigoProduto.Clear();              
                    textDataValidade.Clear();
                    txtCategoriaProduto.Clear();
                    txtPrecoProduto.Clear();
                    txtQtdEstoque.Clear();
                    txtDescricao.Clear();

                    txtNomeProduto.Focus();

                    ProdutoDAO DAO = new ProdutoDAO();
                    DAO.Cadastrar(a);
                }
                else
                {
                    MessageBox.Show("Preencha todos os campos obrigatórios!", "Cadastrar Produto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNomeProduto.Clear();
                    textMarcaProduto.Clear();
                    txtCodigoProduto.Clear();
                    textDataValidade.Clear();
                    txtCategoriaProduto.Clear();
                    txtPrecoProduto.Clear();
                    txtQtdEstoque.Clear();
                    txtDescricao.Clear();

                    txtNomeProduto.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar um novo produto: " + ex.Message, "Castrar Produto", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //botão que leva para o forms de atualização de produto
        private void btAtualizarProduto_Click(object sender, EventArgs e)
        {
            FormAtualizarProduto form = new FormAtualizarProduto();
            form.ShowDialog();

            Close();
        }
    }
}
