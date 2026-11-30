namespace PraxisObjekteA01a;

public class Spielfigur
{
    private string _name;
    private int _maxLeben;
    private int _aktuellesLeben;
    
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
        
        _name = name;
        _maxLeben = maxLeben;
        _aktuellesLeben = _maxLeben;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetMaxLeben()
    {
        return _maxLeben;
    }

    public int GetLeben()
    {
        return _aktuellesLeben;
    }

    // Werte unter 0 werden zu 0, Werte über dem Maximum zum Maximum
    public void SetLeben(int wert)
    {
        if (wert < 0)
        {
            _aktuellesLeben = 0;
        }
        else if (wert > _maxLeben)
        {
            _aktuellesLeben = _maxLeben;
        }
        else
        {
            _aktuellesLeben = wert;
        }
        
        // Elegante version mit Hilfsmethode, die genau das gleich, wie die If-Zweige tun:
        // Parameterreihenfolge: wert, minimum, maximum
        // _aktuellesLeben = Math.Clamp(wert, 0, _maxLeben);
    }
}