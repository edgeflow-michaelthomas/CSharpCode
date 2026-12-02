namespace G05U03_LohnlisteErweitert;

public class Azubi : Mitarbeiter
{
    public int Lehrjahr { get; }
    
    public Azubi(string name, int lehrjahr) : base(name)
    {
        if (lehrjahr < 1 || lehrjahr > 3)
        {
            throw new ArgumentException("Lehrjahr muss zwischen 1 und 3 liegen.");
        }
        
        Lehrjahr = lehrjahr;
    }

    public override string Art => $"Azubi ({Lehrjahr}. Jahr)";

    public override decimal Monatslohn()
    {
        return 950m + 100m * Lehrjahr;
    }
}