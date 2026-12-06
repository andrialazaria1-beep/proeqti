using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

class GamoicaniCifri : Tamashi
{
    private const int MinNumber = 1;
    private const int MaxNumber = 100;

    public GamoicaniCifri(Shedegebi log) : base("Gamoicani Cifri", log) { }

    protected override string Rules
    {
        get { return "Chavifikre cifri 1-dan 100-mde. Getyvi, metia tu naklebi."; }
    }

    protected override void Play()
    {
        int secret = Rng.Next(MinNumber, MaxNumber + 1);
        int attempts = 0;
        int guess;

        do
        {
            guess = Ekrani.ReadNumber("Sheni varianti: ", MinNumber, MaxNumber);
            attempts++;
            if (guess < secret) Ekrani.WriteColor("Metia!", ConsoleColor.Yellow);
            else if (guess > secret) Ekrani.WriteColor("Naklebia!", ConsoleColor.Magenta);
        } while (guess != secret);

        Ekrani.ShowWin();
        Ekrani.WriteColor($"Sworia! Cdebi: {attempts}", ConsoleColor.Green);
        SaveResult($"Gamoicna {secret} {attempts} cdashi");
    }
}