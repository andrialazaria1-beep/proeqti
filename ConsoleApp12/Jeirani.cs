using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

class Jeirani : Tamashi
{
    private readonly string[] names = { "Qva", "Qaxaldi", "Makrateli" };

    public Jeirani(Shedegebi log) : base("Jeirani", log) { }

    protected override string Rules
    {
        get { return "Qva ajobebs makratels, makrateli qaxalds, qaxaldi qvas. Fre-ze tavidan airchiet."; }
    }

    protected override void Play()
    {
        while (true)
        {
            Ekrani.WriteColor("\n1 Qva, 2 Qaxaldi, 3 Makrateli", ConsoleColor.Yellow);

            int bot = Rng.Next(3);
            Ekrani.WriteColor("Botma ukve airchia!", ConsoleColor.Magenta);
            int player = Ekrani.ReadNumber("Airchie: ", 1, 3) - 1;

            Console.WriteLine($"Player: {names[player]} | Boti: {names[bot]}");

            int result = (player - bot + 3) % 3;
            if (result == 0)
            {
                Ekrani.WriteColor("Fre! Tavidan airchiet.", ConsoleColor.Yellow);
                continue;
            }

            if (result == 1)
            {
                Ekrani.ShowWin();
                SaveResult("Moigo: Player");
            }
            else
            {
                Ekrani.ShowLost();
                SaveResult("Moigo: Boti");
            }
            return;
        }
    }
}