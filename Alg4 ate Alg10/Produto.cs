using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Alg4_ate_Alg10
{
    internal class Produto
    {
        private string nome;
        private double preco;
        private int quantidade;

        //Construtor
        public Produto() { }

        public Produto(string nome, double preco, int quantidade)
        {
            this.nome = nome;
            this.preco = preco;
            this.quantidade = quantidade;
        }

        //Getters e Setters
        
        public string GetNome()
        {
            return nome;
        }
        public double GetPreco()
        {
            return preco;
        }
        public int GetQuantidade()
        {
            return quantidade;
        }

        public void SetNome(string nome)
        {
            this.nome = nome;
        }
        public void SetPreco(double preco)
        {
            this.preco = preco;
        }
        public void SetQuantidade(int quantidade)
        {
            this.quantidade = quantidade;
        }

        //Métodos
        public double ValorTotalEmEstoque()
        {
            return preco * quantidade;
        }

        public bool ProdutoDisponivel()
        {
            return quantidade > 0;
        }
    }
}
