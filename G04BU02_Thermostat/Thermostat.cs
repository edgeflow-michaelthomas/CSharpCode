namespace G04BU02_Thermostat;

public class Thermostat
{
    public string Raum { get; }
    public double Temperatur { get; private set; }
    
    public double Minimum { get; } = 5.0;
    public double Maximum { get; } = 30.0;
    
    public double Standard { get; } = 20.0;
    public double Schritt { get; } = 0.5;

    public bool IstFrostschutz { get { return Temperatur <= Minimum; } }

    public Thermostat(string raum)
    {
        if (string.IsNullOrWhiteSpace(raum))
        {
            throw new ArgumentException("Raum darf nicht leer sein");
        }

        Raum = raum.Trim();
        Temperatur = Standard;
    }

    public bool Einstellen(double temperatur)
    {
        if (temperatur < Minimum || temperatur > Maximum)
        {
            return false;
        }
        else
        {
            Temperatur = temperatur;
            return true;
        }
    }
    
    public bool Hoeher()
    {
        return Einstellen(Temperatur + Schritt);
    }
    
    public bool Tiefer()
    {
        return Einstellen(Temperatur - Schritt);
    }

    public string Anzeige()
    {
        return $"{Raum}:  {Temperatur:F1} °C";
    }
}
