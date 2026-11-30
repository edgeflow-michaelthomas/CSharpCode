namespace PraxisObjekteA01b;

public class Spielfigur
{
    public string Name { get; }
    public int MaxLeben { get; }

    public int Leben
    {
        get;
        set
        {
            if (value > MaxLeben)
            {
                field = MaxLeben;
            }
            else if (value < 0)
            {
                field = 0;
            }
            else
            {
                field = value;
            }
        }
    }
    
    public bool IstBesiegt
    {
        get { return Leben <= 0; }
    }

    public string Status
    {
        get { return $"{Name}: {Leben}/{MaxLeben}"; }
    }

    // Name darf nicht leer sein, maxLeben muss positiv sein.
    // Die Figur startet mit vollen Lebenspunkten.
    public Spielfigur(string name, int maxLeben)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("name darf nicht leer sein");
        }

        if (maxLeben <= 0)
        {
            throw new ArgumentOutOfRangeException("MaxLeben muss positiv sein");
        }
        
        Name = name;
        MaxLeben = maxLeben;
        Leben = MaxLeben;
    }

    public void NimmSchaden(int punkte)
    {
        // negative Werte: Exception
        if (punkte < 0)
        {
            throw new ArgumentOutOfRangeException("Punkte muss positiv sein");
        }
        
        Leben -= punkte;
    }

    public void Heilen(int punkte)
    {
        // negative Werte: Exception
        if (punkte < 0)
        {
            throw new ArgumentOutOfRangeException("Punkte muss positiv sein");
        }
        
        // eine besiegte Figur kann nicht geheilt werden
        if (!IstBesiegt)
        {
            Leben += punkte;
        }
    }
}