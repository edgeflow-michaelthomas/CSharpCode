using System.Runtime.InteropServices;

namespace G04BU03_Uhrzeit;

public class Uhrzeit
{
    public int Stunde { get; }
    
    public int Minute { get; }

    public int MinutenSeitMitternacht
    {
        get
        {
            return (Stunde * 60) + Minute;
        }
    }
    
    // Stunde 0 bis 23, Minute 0 bis 59, sonst ArgumentException
    public Uhrzeit(int stunde, int minute)
    {
        if (stunde < 0 || stunde > 23)
        {
            throw new ArgumentException("Stunde muss zwischen 0 und 23 liegen");
        }
        
        if (minute < 0 || minute > 59)
        {
            throw new ArgumentException("Minute muss zwischen 0 und 59 liegen");
        }

        Stunde = stunde;
        Minute = minute;
    }
    
    // neue Uhrzeit; über Mitternacht hinaus geht es am Anfang des Tages weiter,
    // auch bei negativen Minuten
    public Uhrzeit PlusMinuten(int minuten)
    {
        int neueMinutenSeitMitternacht = MinutenSeitMitternacht + minuten;
        
        neueMinutenSeitMitternacht = (neueMinutenSeitMitternacht + 1440) % 1440;
        
        int neueStunde = neueMinutenSeitMitternacht / 60;
        int neueMinute = neueMinutenSeitMitternacht % 60;
        return new Uhrzeit(neueStunde, neueMinute);
    }

    public bool IstVor(Uhrzeit andere)
    {
        return MinutenSeitMitternacht < andere.MinutenSeitMitternacht;
    }
    
    // Differenz in Minuten
    public int MinutenBis(Uhrzeit spaeter)
    {
        if (spaeter.MinutenSeitMitternacht > MinutenSeitMitternacht)
        {
            return spaeter.MinutenSeitMitternacht - MinutenSeitMitternacht;
        }
        else
        {
            return MinutenSeitMitternacht - spaeter.MinutenSeitMitternacht;
        }
    }

    // immer zweistellig: 08:05
    public string AlsText()
    {
        return $"{Stunde:D2}:{Minute:D2}";
    }
}