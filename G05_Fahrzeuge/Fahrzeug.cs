namespace G05_Fahrzeuge;

public abstract class Fahrzeug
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

    public abstract void Hupen();

    public override string ToString()
    {
        return Marke + " " + Kilometer;
    }
}