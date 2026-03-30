using System;

class Program
{
    static void Main()
    {
        string[] nomes = new string[10];
        double[,] notas = new double[10, 3];
        double[] medias = new double[10];

        // Cadastro dos alunos
        for (int i = 0; i < 10; i++)
        {
            Console.Write("\nDigite o nome do aluno: ");
            nomes[i] = Console.ReadLine();

            double soma = 0;

            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Digite a nota {j + 1}: ");
                notas[i, j] = double.Parse(Console.ReadLine());
                soma += notas[i, j];
            }

            medias[i] = soma / 3;
        }

        // Relatório
        Console.WriteLine("\n===== RELATÓRIO DOS ALUNOS =====\n");

        for (int i = 0; i < 10; i++)
        {
            if (medias[i] >= 7)
                Console.ForegroundColor = ConsoleColor.Blue;
            else
                Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Aluno: " + nomes[i]);
            Console.WriteLine("Nota 1: " + notas[i, 0]);
            Console.WriteLine("Nota 2: " + notas[i, 1]);
            Console.WriteLine("Nota 3: " + notas[i, 2]);
            Console.WriteLine("Média: " + medias[i]);

            if (medias[i] >= 7)
                Console.WriteLine("Situação: Aprovado\n");
            else
                Console.WriteLine("Situação: Reprovado\n");

            Console.ResetColor();
        }
    }
}