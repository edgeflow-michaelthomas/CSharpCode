namespace G05U03_LohnlisteErweitert;

public class Stundenkraft : Mitarbeiter
{
    public decimal Stundensatz { get; }
    public int Stunden { get; }

    public Stundenkraft(string name, decimal stundensatz, int stunden)
        : base(name)
    {
        // 174 ist eine "Magic Number". Sie wirkt willkürlich und ist ohne weitere
        // Erklärung nicht nachvollziehbar.
        if (stunden < 0 || stunden > 174)
        {
            throw new ArgumentException("Stunden zahl muss zwischen 0 und 174 liegen");
        }
        
        Stundensatz = stundensatz;
        Stunden = stunden;
    }
    
    public override string Art
    {
        get
        {
            return $"Stunden ({Stunden} h)";
        }
    }

    public override decimal Monatslohn()
    {
        return Stundensatz * Stunden;
    }
}