using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[15];

        // Leitura dos números
        for (int i = 0; i < 15; i++)
        {
            Console.Write("Digite um número: ");
            vetor[i] = int.Parse(Console.ReadLine());
        }

        // Mostrar posições pares
        Console.WriteLine("\nNúmeros nas posições pares:");

        for (int i = 0; i < 15; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine("Posição " + i + ": " + vetor[i]);
            }
        }
    }
}
