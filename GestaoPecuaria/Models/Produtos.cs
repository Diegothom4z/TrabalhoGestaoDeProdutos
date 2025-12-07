using System;
using System.Globalization;
using System.Windows.Forms;

public class Produtos
{
    public int idProduto;
    public string nomeProduto;
    public string marca;
    public string codigo;
    public DateTime dataValidade;
    public string categoria;
    public double precoVenda;
    public double qtdEstoque;
    public string descricao;

    //limita o campo nome a 70 caracteres
    public void NomeProduto(string nomeProduto)
    {
        if (nomeProduto.Length <= 70)
        {
            this.nomeProduto = nomeProduto;
        }
        else
        {
            throw new Exception("O campo nome não pode ter mais de 70 caracteres.");
        }
    }

    //limita o campo nome a 20 caracteres
    public void Marca(string marca)
    {
        if (marca.Length <= 20)
        {
            this.marca = marca;
        }
        else
        {
            throw new Exception("O campo marca não pode ter mais que 20 caracteres.");
        }
    }

    //limita o campo codigo a 20 caracteres
    public void Codigo(string codigo)
    {
        if(codigo.Length <= 20)
        {
            this.codigo = codigo;
        }
        else
        {
            throw new Exception("O campo código do produto não pode ter mais que 20 caracteres");
        }
    }

    //impede que o usuario insira uma data de validade do produto que esteja no passado
    public void DataValidade(DateTime dataValidade)
    {
        if (dataValidade < DateTime.Now)
        {
            throw new Exception("A data de validade não pode estar no passado.");
        }
        this.dataValidade = dataValidade;
    }

    //limita o campo categoria a 30 caracteres
    public void Categoria(string categoria)
    {
        if (categoria.Length <= 30)
        {
            this.categoria = categoria;
        }
        else
        {
            throw new Exception("O campo categoria não pode ter mais que 30 caracteres");
        }
    }

    //impede que o usuario insira um valor muito alto, igual a zero ou menor
    public void PrecoVenda(double preco)
    {
        if (preco <= 0)
        {
            throw new Exception("O preço do produto deve ser maior que zero.");
        }
        else if (preco > 10000)
        {
            throw new Exception("O preço informado é muito alto. Verifique novamente os valores inseridos.");
        }
        this.precoVenda = preco;
    }

    //impede que o usuario insira um valor muito alto, igual a zero ou menor
    public void QtdEstoque(double qtd)
    {
        if (qtd <= 0)
        {
            throw new Exception("A quantidade do produto deve ser maior que zero.");
        }
        else if (qtd > 1000000)
        {
            throw new Exception("A quantidade informado é muito alto. Verifique novamente os valores inseridos.");
        }
        this.qtdEstoque = qtd;
    }


    public void Descricao(string descricao)
    {
        if (descricao.Length > 1000)
        {
            throw new Exception("A observação do animal não pode ter mais de 1000 caracteres.");
        }

        this.descricao = descricao;
    }

    public bool ConfirmarDados()
    {
        string mensagem = "Nome do Produto: " + this.nomeProduto + "\n" +
                          "Marca: " + this.marca + "\n" +
                          "Código: " + this.codigo + "\n" +
                          "Data de Validade: " + this.dataValidade + "\n" +
                          "Categoria: " + this.categoria + "\n" +
                          "Preço de Venda: " + this.precoVenda + "\n" +
                          "Quantidade Estoque: " + this.qtdEstoque + "\n" +
                          "Observação: " + this.descricao;

        DialogResult no = MessageBox.Show(mensagem, "Confirme os dados inseridos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        return no == DialogResult.Yes;
    }
}


