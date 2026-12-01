namespace PraxisObjekteA02_Warenkorb;

public class Position
{
    public Artikel Item { get; }

    public int Menge
    {
        get;
        set
        {
            if (value < 1 || value > 99)
            {
                throw new ArgumentException("Menge muss zwischen 1 und 99 liegen");
            }

            field = value;
        }
    }

    public decimal Summe
    {
        get
        {
            return Item.Preis * Menge;
        }
    }
    
    public Position(Artikel artikel, int menge)
    {
        if (artikel == null)
        {
            throw new ArgumentException("Artikel darf nicht null sein");
        }

        Item = artikel;
        Menge = menge;
    }
}