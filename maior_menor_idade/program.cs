//Crie um programa que leia a idade de uma pessoa e informe se ela é maior ou menor de idade.

using System;
using System.Threading;

class Program
{
    static void Main()
    {

        Console.Write("Digite sua idade: ");
        int idade = int.Parse(Console.ReadLine());

 Console.Write("Verificando idade");

        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.WriteLine(".");
        Thread.Sleep(1000);

        if (idade >= 18)
        {
            Console.WriteLine("Você é maior de idade!");
        }
        else
        {
            Console.WriteLine("Você é menor de idade!");
        }
    }
}