using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova_12._12._2025
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Estoque { get; set; }    
        public void ExibirInformacoes()
        {
            Console.WriteLine($"ID: {Id}, Nome: {Nome}, Preço: {Preco:C}, Estoque: {Estoque}");
        }
        public void AdicionarEstoque(int qtd)
        {
            if (qtd > 0)
            {
                Estoque += qtd;
                Console.WriteLine($"{qtd} unidades adicionadas ao estoque de {Nome}. Novo estoque: {Estoque}");
            }
            else
            {
                Console.WriteLine("Quantidade inválida para adicionar ao estoque.");
            }
        }
        public void RemoverEstoque(int qtd)
        {
            if (qtd > 0 && qtd <= Estoque)
            {
                Estoque -= qtd;
                Console.WriteLine($"{qtd} unidades removidas do estoque de {Nome}. Novo estoque: {Estoque}");
            }
            else
            {
                Console.WriteLine("Quantidade inválida para remover do estoque.");
            }
        }
    }
}