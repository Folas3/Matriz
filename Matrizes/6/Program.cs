using System;

class Program
{
    static void Main()
    {
        char[,] tabuleiro = new char[3, 3];
        int jogadas = 0;
        bool venceu = false;

        // Inicializar tabuleiro
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                tabuleiro[i, j] = '-';
            }
        }

        while (jogadas < 9 && !venceu)
        {
            Console.Clear();
            MostrarTabuleiro(tabuleiro);

            int linha, coluna;
            char jogador;

            if (jogadas % 2 == 0)
                jogador = 'X';
            else
                jogador = 'O';

            Console.WriteLine($"\nJogador {jogador}");
            Console.Write("Linha (0 a 2): ");
            linha = int.Parse(Console.ReadLine());

            Console.Write("Coluna (0 a 2): ");
            coluna = int.Parse(Console.ReadLine());

            if (tabuleiro[linha, coluna] == '-')
            {
                tabuleiro[linha, coluna] = jogador;
                jogadas++;
                venceu = VerificarVitoria(tabuleiro, jogador);
            }
            else
            {
                Console.WriteLine("Posição ocupada! Pressione Enter...");
                Console.ReadLine();
            }
        }

        Console.Clear();
        MostrarTabuleiro(tabuleiro);

        if (venceu)
        {
            if ((jogadas - 1) % 2 == 0)
                Console.WriteLine("\nJogador X venceu!");
            else
                Console.WriteLine("\nJogador O venceu!");
        }
        else
        {
            Console.WriteLine("\nEmpate!");
        }
    }

    static void MostrarTabuleiro(char[,] t)
    {
        Console.WriteLine("JOGO DA VELHA\n");

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(t[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

    static bool VerificarVitoria(char[,] t, char jogador)
    {
        // Linhas
        for (int i = 0; i < 3; i++)
        {
            if (t[i, 0] == jogador && t[i, 1] == jogador && t[i, 2] == jogador)
                return true;
        }

        // Colunas
        for (int j = 0; j < 3; j++)
        {
            if (t[0, j] == jogador && t[1, j] == jogador && t[2, j] == jogador)
                return true;
        }

        // Diagonal principal
        if (t[0, 0] == jogador && t[1, 1] == jogador && t[2, 2] == jogador)
            return true;

        // Diagonal secundária
        if (t[0, 2] == jogador && t[1, 1] == jogador && t[2, 0] == jogador)
            return true;

        return false;
    }
}