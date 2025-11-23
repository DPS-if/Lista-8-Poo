using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Alg4_ate_Alg10
{
    internal class Estoque
    {
        private List<Produto> prods = new List<Produto>();

        //Construtores

        public Estoque() { }
        public Estoque(List<Produto> prods)
        {
            this.prods = prods;
        }

        //Getters e Setters
        public List<Produto> GetProds()
        {
            return prods;
        }

        public void SetProds(List<Produto> prods)
        {
            this.prods = prods;
        }

        //Métodos
        public double ValorTotalEmEstoque()
        {
            double total = 0;
            foreach (Produto p in prods)
            {
                total += p.ValorTotalEmEstoque();
            }
            return total;
        }

        public void AdicionarProduto(Produto p)
        {
            prods.Add(p);
        }
        public void RemoverProduto(Produto p)
        {
            prods.Remove(p);
        }
        public Produto BuscarProdutoPorNome(string nome)
        {
            foreach (Produto p in prods)
            {
                if (p.GetNome() == nome)
                {
                    return p;
                }
            }
            return null;
        }
        public void MostrarProdutos()
        {
            foreach (Produto p in prods)
            {
                Console.WriteLine("Nome: " + p.GetNome() + ", Preço: " + p.GetPreco() + ", Quantidade: " + p.GetQuantidade());
            }
        }
        public int QuantidadeDeProdutos()
        {
            return prods.Count;
        }  

    }
}
