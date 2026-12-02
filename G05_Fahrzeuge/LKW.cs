namespace G05_Fahrzeuge;

public class LKW : Fahrzeug
{
    public LKW(string marke, double zuladung) : base(marke)
    {
        Zuladung = zuladung;
    }

    public double Zuladung {get; private set;} = 0;

    public override void Hupen()
    {
        Console.WriteLine("TUUUUUUUT");
    }

    public override string ToString()
    {
        return "LKW groß!!! " + Marke + " " + Zuladung + " kg. Ich bin schon " + Kilometer + " km gefahren.";
    }
}