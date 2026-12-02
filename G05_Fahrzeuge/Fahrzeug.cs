namespace G05_Fahrzeuge;

public class Fahrzeug
{
    public string Marke { get; }
    public int Kilometer { get; protected set; } = 0;
    public string Farbe { get; set; } = "silber";
    
    public Fahrzeug(string marke)
    {
        Marke = marke;
    }

    public void Fahre(int km)
    {
        Kilometer += km;
    }
    
    public virtual void Hupen()
    {
        Console.WriteLine("Möp");
    }

    public override string ToString()
    {
        return Marke + " " + Kilometer;
    }
}