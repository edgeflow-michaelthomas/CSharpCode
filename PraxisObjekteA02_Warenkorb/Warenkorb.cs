using System.Text;

namespace PraxisObjekteA02_Warenkorb;

public class Warenkorb
{
    // Ist der Artikel schon im Korb, wird die Menge erhöht - keine zweite Position
    public void Hinzufuegen(Artikel artikel, int menge)
    {
        throw new NotImplementedException();
    }

    // false, wenn der Artikel nicht im Korb ist
    public bool MengeAendern(string name, int menge)
    {
        throw new NotImplementedException();
    }

    // false, wenn der Artikel nicht im Korb ist
    public bool Entfernen(string name)
    {
        throw new NotImplementedException();
    }

    // nur ein Gutschein pro Warenkorb
    public bool GutscheinEinloesen(Gutschein gutschein)
    {
        throw new NotImplementedException();
    }

    private Position? Finde(string name)
    {
        throw new NotImplementedException();
    }

    // siehe Ausgabe
    public string Beleg()
    {
        StringBuilder sb = new StringBuilder();
        
        throw new NotImplementedException();
    }
}