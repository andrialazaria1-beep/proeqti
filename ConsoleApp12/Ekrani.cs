using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

static class Ekrani
{
    public static void WriteColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static int ReadNumber(string text, int min, int max)
    {
        while (true)
        {
            Console.Write(text);
            string? input = Console.ReadLine();
            if (input == null) Environment.Exit(0);
            if (int.TryParse(input, out int number) && number >= min && number <= max)
                return number;
            WriteColor($"Sheiyvane ricxvi {min}-dan {max}-mde!", ConsoleColor.Red);
        }
    }

    public static bool ChooseBot()
    {
        WriteColor("\n1 Erti player (bottan)", ConsoleColor.Yellow);
        WriteColor("2 Ori player", ConsoleColor.Yellow);
        return ReadNumber("Airchie: ", 1, 2) == 1;
    }

    public static void ShowWin()
    {
        Console.WriteLine();
        WriteColor(@"__    __  ____   _    _     __          __ _____  _   _", ConsoleColor.Green);
        WriteColor(@"\ \  / / / __ \ | |  | |    \ \        / /|_   _|| \ | |", ConsoleColor.Green);
        WriteColor(@" \ \/ / | |  | || |  | |     \ \  /\  / /   | |  |  \| |", ConsoleColor.Green);
        WriteColor(@"  |  |  | |__| || |__| |      \ \/  \/ /   _| |_ | |\  |", ConsoleColor.Green);
        WriteColor(@"  |__|   \____/  \____/        \__/\__/   |_____||_| \_|", ConsoleColor.Green);
        Console.WriteLine();
    }

    public static void ShowLost()
    {
        Console.WriteLine();
        WriteColor(@"__    __  ____   _    _      _        ____    _____  _______", ConsoleColor.Red);
        WriteColor(@"\ \  / / / __ \ | |  | |    | |      / __ \  / ____||__   __|", ConsoleColor.Red);
        WriteColor(@" \ \/ / | |  | || |  | |    | |     | |  | | \ \__     | |", ConsoleColor.Red);
        WriteColor(@"  |  |  | |__| || |__| |    | |____ | |__| | __\  \    | |", ConsoleColor.Red);
        WriteColor(@"  |__|   \____/  \____/     |______| \____/ |_____/    |_|", ConsoleColor.Red);
        Console.WriteLine();
    }
}