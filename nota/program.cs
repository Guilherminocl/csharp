//Crie um programa que leia uma nota de 0 a 100 e informe se o aluno foi aprovado, ficou de recuperação ou foi reprovado.

using System;
using System.Threading;

class Program
{
    static void Main()
    {

        Console.Write("Digite sua nota: ");
        int nota = int.Parse(Console.ReadLine());

        Console.Write("Verificando nota");

        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.WriteLine(".");
        Thread.Sleep(1000);

        if (nota == 100)
        {
            Console.WriteLine("Você gabaritou!");
        }
        else if (nota >= 70)
        {
            Console.WriteLine("Você foi aprovado!");
        }
        else if (nota < 70)
        {
            Console.WriteLine("Você ficou de recuperação!");
        }
        else
        {
            Console.WriteLine("Você foi reprovado!");
        }
    }
}