using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alg4_ate_Alg10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Estoque estoque = new Estoque();
            Produto p1 = new Produto("Vara de pesca", 300, 5);
            Produto p2 = new Produto("Linha de pesca", 50, 10);
            Produto p3 = new Produto("isca", 10, 100);
            Produto p4 = new Produto("carretilha", 150, 7); 
            Produto p5 = new Produto("Colete salva vidas", 200, 15);

            estoque.AdicionarProduto(p1);
            estoque.AdicionarProduto(p2);
            estoque.AdicionarProduto(p3);
            estoque.AdicionarProduto(p4);
            estoque.AdicionarProduto(p5);


            do
            {
                Console.WriteLine("Bem vindo ao sistema de estoque!");
                Console.WriteLine("1 - Adicionar produto");
                Console.WriteLine("2 - Remover produto");
                Console.WriteLine("3 - Buscar produto por nome");
                Console.WriteLine("4 - Valor total em estoque");
                Console.WriteLine("5 - Quantidade de produtos em estoque");
                Console.WriteLine("6 - Mostrar todos os produtos");
                Console.WriteLine("0 - Sair");

                int n;
                Console.Write("Digite a opção desejada: ");
                n = int.Parse(Console.ReadLine());
                if (n == 0)
                {
                    break;
                }
                else if (n == 1)
                {
                    Console.Write("Digite o nome do produto: ");
                    string nome = Console.ReadLine();
                    Console.Write("Digite o preço do produto: ");
                    double preco = double.Parse(Console.ReadLine());
                    Console.Write("Digite a quantidade do produto: ");
                    int quantidade = int.Parse(Console.ReadLine());
                    Produto p = new Produto(nome, preco, quantidade);
                    estoque.AdicionarProduto(p);
                    Console.WriteLine("Produto adicionado com sucesso!");
                }
                else if (n == 2)
                {
                    Console.Write("Digite o nome do produto a ser removido: ");
                    string nome = Console.ReadLine();
                    Produto p = estoque.BuscarProdutoPorNome(nome);
                    if (p != null)
                    {
                        estoque.RemoverProduto(p);
                        Console.WriteLine("Produto removido com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Produto não encontrado!");
                    }
                }
                else if (n == 3)
                {
                    Console.Write("Digite o nome do produto a ser buscado: ");
                    string nome = Console.ReadLine();
                    Produto p = estoque.BuscarProdutoPorNome(nome);
                    if (p != null)
                    {
                        Console.WriteLine($"Produto encontrado: {p.GetNome()}, Preço: {p.GetPreco()}, Quantidade: {p.GetQuantidade()}");
                    }
                    else
                    {
                        Console.WriteLine("Produto não encontrado!");
                    }
                }
                else if (n == 4)
                {
                    double total = estoque.ValorTotalEmEstoque();
                    Console.WriteLine($"Valor total em estoque: {total}");
                }
                else if (n == 5)
                {
                    int count = estoque.GetProds().Count;
                    Console.WriteLine($"Quantidade de produtos em estoque: {count}");
                }
                else if (n == 6)
                {
                    List<Produto> prods = estoque.GetProds();
                    foreach (Produto p in prods)
                    {
                        Console.WriteLine($"Produto: {p.GetNome()}, Preço: {p.GetPreco()}, Quantidade: {p.GetQuantidade()}");
                    }
                }
                else
                {
                    Console.WriteLine("Opção inválida!");
                }
            } while (true);
        }
    }
}
