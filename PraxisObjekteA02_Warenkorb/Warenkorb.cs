using System.Text;

namespace PraxisObjekteA02_Warenkorb;

public class Warenkorb
{
    private List<Position> _positionen = new List<Position>();
    private Gutschein _gutschein = null;

    public int AnzahlArtikel
    {
        get
        {
            int anzahl = 0;
            foreach (var position in _positionen)
            {
                anzahl += position.Menge;
            }
            return anzahl;
        }
    }

    public decimal Zwischensumme
    {
        get
        {
            decimal summe = 0;
            foreach (var position in _positionen)
            {
                summe += position.Summe;
            }
            return summe;
        }
    }

    public decimal Rabatt
    {
        get
        {
            if (_gutschein == null)
            {
                return 0m;
            }
            
            return Math.Round(Zwischensumme * _gutschein.Prozent / 100m, 2);
        }
    }

    public decimal Gesamt
    {
        get
        {
            return Zwischensumme - Rabatt;
        }
    }
    
    // Ist der Artikel schon im Korb, wird die Menge erhöht - keine zweite Position
    public void Hinzufuegen(Artikel artikel, int menge)
    {
        if (artikel == null)
        {
            throw new ArgumentException("Artikel darf nicht null sein");
        }
        
        if (menge < 1 || menge > 99)
        {
            throw new ArgumentException("Menge muss zwischen 1 und 99 liegen");
        }
        
        Position gefundenePosition = Finde(artikel.Name);

        if (gefundenePosition != null)
        {
            gefundenePosition.Menge += menge;
        }
        else
        {
            _positionen.Add(new Position(artikel, menge));
        }
    }

    // false, wenn der Artikel nicht im Korb ist
    public bool MengeAendern(string name, int menge)
    {
        Position gefundenePosition = Finde(name);

        if (gefundenePosition == null)
        {
            return false;
        }
        else
        {
            gefundenePosition.Menge = menge;
            return true;
        }
    }

    // false, wenn der Artikel nicht im Korb ist
    public bool Entfernen(string name)
    {
        Position gefundenePosition = Finde(name);

        if (gefundenePosition == null)
        {
            return false;
        }
        else
        {
            _positionen.Remove(gefundenePosition);
            return true;
        }
    }

    // nur ein Gutschein pro Warenkorb
    public bool GutscheinEinloesen(Gutschein gutschein)
    {
        // es wurde kein Gutschein übergeben
        if (gutschein == null)
        {
            throw new ArgumentException("Gutschein darf nicht null sein!");
        }
        
        // noch kein Gutschein eingelöst
        if (_gutschein == null)
        {
            _gutschein = gutschein;
            return true;
        }
        else
        {
            // es wurde bereits ein Gutschein eingelöst
            return false;
        }
    }

    private Position? Finde(string name)
    {
        foreach (var position in _positionen)
        {
            if (position.Item.Name == name)
            {
                return position;
            }
        }
        
        return null;
    }

    // siehe Ausgabe
    //  3 x Kaffee 500 g 6,49 € 19,47 €
    //  1 x Tasse 8,90 € 8,90 €
    //  3 x Filtertüten 1,99 € 5,97 €
    // Zwischensumme 34,34 €
    // Gesamt (7 Artikel) 34,34 €
    public string Beleg()
    {
        StringBuilder sb = new StringBuilder();

        foreach (var position in _positionen)
        {
            sb.AppendLine($"{position.Menge,2} x {position.Item.Name,-12} {position.Item.Preis,8:C} {position.Summe,10:C}");
        }

        sb.AppendLine($"Zwischensumme: {Zwischensumme,22:C}");

        if (_gutschein != null)
        {
            string gutscheinLabel = $"Gutschein {_gutschein.Code}";
            sb.AppendLine($"{gutscheinLabel,-28} {-Rabatt,8:C}");
        }
        
        sb.AppendLine($"Gesamt ({AnzahlArtikel} Artikel) {Gesamt,18:C}");
        
        return sb.ToString();
    }
}