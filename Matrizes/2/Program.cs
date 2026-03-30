using System;

class Program
{
    static void Main()
    {
        string[] nomes = new string[10];
        double[] precos = new double[10];
        double valor;

        // Cadastro dos produtos
        for (int i = 0; i < 10; i++)
        {
            Console.Write("Nome do produto: ");
            nomes[i] = Console.ReadLine();

            Console.Write("Preço do produto: ");
            precos[i] = double.Parse(Console.ReadLine());
        }

        // Pesquisa
        Console.Write("\nDigite um valor para pesquisa: ");
        valor = double.Parse(Console.ReadLine());

        Console.WriteLine("\nProdutos com preço até " + valor + ":");

        for (int i = 0; i < 10; i++)
        {
            if (precos[i] <= valor)
            {
                Console.WriteLine(nomes[i] + " - R$ " + precos[i]);
            }
        }
    }
}