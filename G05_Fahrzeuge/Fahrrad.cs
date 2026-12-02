namespace G05_Fahrzeuge;

public class Fahrrad : Fahrzeug
{
    public int RadGroesse { get; }
    
    public Fahrrad(string marke, int radGroesse) : base(marke)
    {
        RadGroesse = radGroesse;
    }

    public override void Hupen()
    {
        Console.WriteLine("Klingeling");
    }

    public void KilometerReset()
    {
        Kilometer = 0;
    }

    public void FahrradUmlackieren(string neueFarbe)
    {
        Farbe = neueFarbe;
    }

    public override string ToString()
    {
        return base.ToString() + " " + RadGroesse;
    }
}