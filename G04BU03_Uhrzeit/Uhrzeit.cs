namespace G04BU03_Uhrzeit;

public class Uhrzeit
{
    // Stunde 0 bis 23, Minute 0 bis 59, sonst ArgumentException
    public Uhrzeit(int stunde, int minute)
    {
        throw new NotImplementedException();
    }
    
    // neue Uhrzeit; über Mitternacht hinaus geht es am Anfang des Tages weiter,
    // auch bei negativen Minuten
    public Uhrzeit PlusMinuten(int minuten)
    {
        throw new NotImplementedException();
    }

    public bool IstVor(Uhrzeit andere)
    {
        throw new NotImplementedException();
    }
    
    // Differenz in Minuten
    public int MinutenBis(Uhrzeit spaeter)
    {
        throw new NotImplementedException();
    }

    // immer zweistellig: 08:05
    public string AlsText()
    {
        throw new NotImplementedException();
    }
}