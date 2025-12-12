﻿
using System;
using System.Collections.Generic;
using Prova_12._12._2025;


//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


double soma = 0;
bool continuar = true;

while (continuar)
{
    Console.WriteLine("\nDigite um número, para sair digite '0");
    double numero = double.Parse(Console.ReadLine()!);

    if (numero == 0)
    {
        continuar = false;
    }
    else
    {
        soma += int.Parse(Console.ReadLine()!);
    }
}

Console.WriteLine($"\nA soma dos números que você digitou é = {soma}\n");


//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


bool repitir = true;

while (repitir)
{
    Console.WriteLine("\nDigite a senha");
    int senha = int.Parse(Console.ReadLine()!);
    if (senha == 1234)
    {
        repitir = false;
        Console.WriteLine("\nAté mais\n");
    }
    else
    {
        Console.WriteLine("\nA senha correta é '1234");
    }
}


//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


bool zero = true;
int cinquenta = 50;

Console.WriteLine("\nTodos os número de 50 a 0\n");

while (zero)
{
    Console.WriteLine(cinquenta);
    if (cinquenta == 0)
    {
        zero = false;
    }
    cinquenta--;
}

Console.WriteLine("\nAté mais\n");


//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


Console.WriteLine("Quantos alunos existem nesta sala?");
int qAlunos = int.Parse(Console.ReadLine()!);

double[,] alunos = new double[qAlunos, 3];
double[] media = new double[qAlunos];

for (int i = 0; i < qAlunos; i++)
{
    double total = 0;
    Console.WriteLine($"Digite as notas do {i + 1}° aluno");
    for (int j = 0; j < 3; j++)
    {
        Console.Write($"{j + 1}° nota = ");
        alunos[i, j] = double.Parse(Console.ReadLine()!);
        total += alunos[i, j];
    }
    media[i] = total / 3;
}


Console.WriteLine("\nAluno\tNota1\tNota2\tNota3\tMedia");


for (int i = 0; i < qAlunos; i++)
{
    Console.Write($"{i + 1}° aluno");
    for (int j = 0; j < 3; j++)
    {
        Console.Write($"\t{j + 1}");
    }
    Console.WriteLine($"\t{media[i]}");
}


//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


List<Produto> produtos = new List<Produto>
{
    new Produto { Id = 1, Nome = "Camiseta", Preco = 49.90, Estoque = 100 },
    new Produto { Id = 2, Nome = "Calça Jeans", Preco = 99.90, Estoque = 50 },
    new Produto { Id = 3, Nome = "Tênis", Preco = 149.90, Estoque = 30 },
    new Produto { Id = 4, Nome = "Boné", Preco = 29.90, Estoque = 75 }
};



bool executar = true;
while (executar)
{
    Console.WriteLine("\nMenu:");
    Console.WriteLine("1. Listar produtos");
    Console.WriteLine("2. Adicionar produto");
    Console.WriteLine("3. Buscar por nome");
    Console.WriteLine("4. Aumentar estoque");
    Console.WriteLine("5. Diminuir estoque");
    Console.WriteLine("6. Sair");
    Console.Write("Escolha uma opção: ");
    string opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            Console.WriteLine("\nLista de Produtos:\n");
            foreach (var p in produtos)
            {
                p.ExibirInformacoes();
            }
            break;
        case "2":
            Console.WriteLine("\nAdicionar novo produto:");
            Console.WriteLine("Digite o ID do produto: ");
            int id = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o nome do produto: ");
            string nome = Console.ReadLine()!;
            Console.WriteLine("Digite o preço do produto: ");
            double preco = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o estoque do produto: ");
            int estoque = int.Parse(Console.ReadLine()!);
            produtos.Add(new Produto { Id = id, Nome = nome, Preco = preco, Estoque = estoque });
            break;
        case "3":
            Console.WriteLine("\nBuscar produto por nome:");
            Console.WriteLine("Digite o nome do produto: ");
            string buscaNome = Console.ReadLine()!;
            var produtoEncontrado = produtos.Find(p => p.Nome.Equals(buscaNome, StringComparison.OrdinalIgnoreCase));
            if (produtoEncontrado != null)
            {
                produtoEncontrado.ExibirInformacoes();
            }
            else
            {
                Console.WriteLine("Produto não encontrado.");
            }
            break;
        case "4":
            Console.WriteLine("\nAumentar estoque");
            Console.WriteLine("Digite o ID do produto: ");
            int idProduto = int.Parse(Console.ReadLine()!);
            var produto = produtos.Find(p => p.Id == idProduto);
            if (produto != null)
            {
                Console.WriteLine("Digite a quantidade a ser adicionada: ");
                int quantidade = int.Parse(Console.ReadLine()!);
                produto.AdicionarEstoque(quantidade);
            }
            else
            {
                Console.WriteLine("Produto não encontrado.");
            }
            break;
        case "5":
            Console.WriteLine("\nDiminuir estoque");
            Console.WriteLine("Digite o ID do produto: ");
            int idProd = int.Parse(Console.ReadLine()!);
            var prod = produtos.Find(p => p.Id == idProd);
            if (prod != null)
            {
                Console.WriteLine("Digite a quantidade a ser removida: ");
                int quantidade = int.Parse(Console.ReadLine()!);
                prod.RemoverEstoque(quantidade);
            }
            else
            {
                Console.WriteLine("Produto não encontrado.");
            }
            break;
        case "6":
            executar = false;
            Console.WriteLine("Saindo do programa...");
            break;
        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;
    }
}



