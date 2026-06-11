//Crie um programa que leia o preço de um produto e a quantidade comprada, exibindo o valor total.

using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Write("Digite o preço do produto: ");
        decimal preco = decimal.Parse(Console.ReadLine());

        Console.Write("Digite a quantidade comprada: ");
        int quantidade = int.Parse(Console.ReadLine());

        decimal total = preco * quantidade;

        Console.Write("Calculando");
        
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.WriteLine(".");
        Thread.Sleep(1000);

        Console.WriteLine("Valor total da compra: R$ " + total);
    }
}