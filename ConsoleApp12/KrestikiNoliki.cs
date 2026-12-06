using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

class KrestikiNoliki : Tamashi
{
    private char[] board = new char[9];

    private static readonly int[][] Lines =
    {
        new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8},
        new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8},
        new[] {0,4,8}, new[] {2,4,6}
    };

    public KrestikiNoliki(Shedegebi log) : base("Krestiki Noliki", log) { }

    protected override string Rules
    {
        get { return "X da O rigrigobit irchevs ujras (1-9). Vinc sams ert xazze chaawyobs, is imarjvebs."; }
    }

    protected override void Play()
    {
        bool vsBot = Ekrani.ChooseBot();
        for (int i = 0; i < 9; i++) board[i] = (char)('1' + i);
        char player = 'X';
        int moves = 0;

        while (true)
        {
            int cell;

            if (vsBot && player == 'O')
            {
                cell = BotMove();
                Ekrani.WriteColor("\nBoti fikrobs...", ConsoleColor.DarkGray);
                Thread.Sleep(1000);
                Ekrani.WriteColor($">>> Botma airchia: {cell + 1} <<<", ConsoleColor.Magenta);
                Thread.Sleep(1000);
            }
            else
            {
                PrintBoard();
                cell = Ekrani.ReadNumber($"Player {player}, airchie ujra (1-9): ", 1, 9) - 1;
            }

            if (!IsFree(cell))
            {
                Ekrani.WriteColor("Es ujra dakavebulia!", ConsoleColor.Red);
                continue;
            }

            board[cell] = player;
            moves++;

            if (Lines.Any(line => line.All(n => board[n] == player)))
            {
                PrintBoard();
                if (!vsBot)
                {
                    Ekrani.WriteColor($"Gaimarja: {player}!", ConsoleColor.Green);
                    SaveResult($"{player} gaimarja (ori player)");
                }
                else if (player == 'X')
                {
                    Ekrani.ShowWin();
                    SaveResult("Playerma moigo (bottan)");
                }
                else
                {
                    Ekrani.ShowLost();
                    SaveResult("Botma moigo");
                }
                return;
            }

            if (moves == 9)
            {
                PrintBoard();
                Ekrani.WriteColor("Fre!", ConsoleColor.Yellow);
                SaveResult("Fre");
                return;
            }

            player = player == 'X' ? 'O' : 'X';
        }
    }

    private bool IsFree(int index)
    {
        return board[index] != 'X' && board[index] != 'O';
    }

    private int BotMove()
    {
        foreach (char symbol in new[] { 'O', 'X' })
        {
            foreach (int[] line in Lines)
            {
                if (line.Count(n => board[n] == symbol) == 2)
                {
                    foreach (int cell in line)
                    {
                        if (IsFree(cell)) return cell;
                    }
                }
            }
        }

        int[] free = Enumerable.Range(0, 9).Where(n => IsFree(n)).ToArray();
        return free[Rng.Next(free.Length)];
    }

    private void PrintCell(char c)
    {
        if (c == 'X') Console.ForegroundColor = ConsoleColor.Red;
        else if (c == 'O') Console.ForegroundColor = ConsoleColor.Cyan;
        else Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(c);
        Console.ResetColor();
    }

    private void PrintBoard()
    {
        Console.WriteLine();
        for (int row = 0; row < 3; row++)
        {
            Console.Write(" ");
            for (int col = 0; col < 3; col++)
            {
                PrintCell(board[row * 3 + col]);
                if (col < 2) Console.Write(" | ");
            }
            Console.WriteLine();
            if (row < 2) Console.WriteLine("---+---+---");
        }
        Console.WriteLine();
    }
}