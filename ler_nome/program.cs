    //Crie um programa que leia o nome de uma pessoa e exiba uma mensagem de boas-vindas.

    using System;
    using System.Threading;

    class Program
    {
        static void Main()
        {
            Console.Write("Seja Bem Vindo");

            Thread.Sleep(1000);
            Console.Write("!");
            Thread.Sleep(1000);
            Console.Write("!");
            Thread.Sleep(1000);
            Console.WriteLine("!");
            Thread.Sleep(1000);


            Console.Write("Digite seu nome: ");
            string nome = Console.ReadLine();

            Console.WriteLine("Seja bem-vindo, " + nome + "!");
        }
    }