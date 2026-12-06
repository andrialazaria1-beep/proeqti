using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

class Shedegebi
{
    private readonly string path;

    public Shedegebi(string fileName)
    {
        path = Path.Combine(AppContext.BaseDirectory, fileName);
    }

    public void Save(string game, string result)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {game} | {result}";
        File.AppendAllText(path, line + Environment.NewLine, Encoding.UTF8);
    }

    public void Show()
    {
        if (!File.Exists(path))
        {
            Ekrani.WriteColor("\nShedegebi jer ar aris.", ConsoleColor.Yellow);
            return;
        }

        Ekrani.WriteColor("\n===== Shedegebi =====", ConsoleColor.Cyan);
        foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            Console.WriteLine(line);
        Ekrani.WriteColor($"Faili: {path}", ConsoleColor.DarkGray);
    }

    public void Clear()
    {
        if (!File.Exists(path))
        {
            Ekrani.WriteColor("\nWasashleli shedegebi ar aris.", ConsoleColor.Yellow);
            return;
        }

        Ekrani.WriteColor("\nNamdvilad ginda shedegebis washla?", ConsoleColor.Yellow);
        Ekrani.WriteColor("1 Diax", ConsoleColor.Yellow);
        Ekrani.WriteColor("2 Ara", ConsoleColor.Yellow);
        if (Ekrani.ReadNumber("Airchie: ", 1, 2) != 1) return;

        File.Delete(path);
        Ekrani.WriteColor("Shedegebis faili washlilia.", ConsoleColor.Green);
    }
}