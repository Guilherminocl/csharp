//Crie um programa que leia dois números inteiros e exiba a soma.

using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Write("Calculando");
        
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.WriteLine(".");
        Thread.Sleep(1000);

        Console.Write("Digite o primeiro número: ");
        int numero1 = int.Parse(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        int numero2 = int.Parse(Console.ReadLine());

        int soma = numero1 + numero2;

        Console.WriteLine("A soma dos números é: " + soma);
    }
}