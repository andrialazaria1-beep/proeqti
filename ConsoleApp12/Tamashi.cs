using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

abstract class Tamashi
{
    private readonly string name;
    private readonly Shedegebi log;

    protected static readonly Random Rng = new Random();

    protected Tamashi(string name, Shedegebi log)
    {
        this.name = name;
        this.log = log;
    }

    public string Name
    {
        get { return name; }
    }

    protected abstract string Rules { get; }

    protected abstract void Play();

    public void Start()
    {
        Ekrani.WriteColor($"\n--- {name} ---", ConsoleColor.Cyan);
        Ekrani.WriteColor(Rules, ConsoleColor.Gray);
        Play();
    }

    protected void SaveResult(string result)
    {
        log.Save(name, result);
    }
}