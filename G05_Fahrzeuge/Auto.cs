namespace G05_Fahrzeuge;

public class Auto : Fahrzeug
{
    public int AnzahlTueren { get; }
    
    public Auto(string marke, int anzahlTueren) : base(marke)
    {
        AnzahlTueren = anzahlTueren;
    }

    public override void Hupen()
    {
        Console.WriteLine("Mööp");
    }

    public override string ToString()
    {
        return "Ich bin ein Auto der Marke " + Marke + " mit " + AnzahlTueren + " Türen";
    }
}