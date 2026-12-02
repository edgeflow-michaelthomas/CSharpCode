namespace G05_Formen;

public class Kreis : Form
{
    public double Radius
    {
        get;
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Radius muss größer 0 sein.");
            }
            
            field = value;
        }
    }

    public Kreis(double radius)
    {
        Radius = radius;
    }

    public override double Umfang()
    {
        return 2 * Math.PI * Radius;
    }

    public override double Flaeche()
    {
        return Math.PI * Radius * Radius;
    }

    public override string ToString()
    {
        return $"Kreis {Radius}: Fläche {Flaeche():F2}, Umfang {Umfang():F2}";
    }

    public override Form Skaliere(double faktor)
    {
        return new Kreis(Radius * faktor);
    }
}