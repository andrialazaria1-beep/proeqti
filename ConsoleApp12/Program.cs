using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

Console.OutputEncoding = Encoding.UTF8;

Shedegebi log = new Shedegebi("shedegebi.txt");

List<Tamashi> games = new List<Tamashi>
{
    new KrestikiNoliki(log),
    new GamoicaniCifri(log),
    new Jeirani(log)
};

while (true)
{
    Ekrani.WriteColor("\n_-_-_Mini Tamashebi_-_-_", ConsoleColor.Cyan);

    for (int i = 0; i < games.Count; i++)
        Ekrani.WriteColor($"{i + 1} {games[i].Name}", ConsoleColor.Yellow);

    Ekrani.WriteColor($"{games.Count + 1} Shedegebis naxva", ConsoleColor.Yellow);
    Ekrani.WriteColor($"{games.Count + 2} Shedegebis washla", ConsoleColor.Yellow);

    int choice = Ekrani.ReadNumber("Airchie: ", 1, games.Count + 2);

    if (choice <= games.Count) games[choice - 1].Start();
    else if (choice == games.Count + 1) log.Show();
    else log.Clear();
}