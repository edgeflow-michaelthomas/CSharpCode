namespace G05U03_LohnlisteErweitert;

public class Angestellter : Mitarbeiter
{
    public override string Art
    {
        get
        {
            return "Angestellter";
        }
    }

    public decimal Gehalt { get; }
    
    public Angestellter(string name, decimal gehalt) : base(name)
    {
        if (gehalt <= 0)
        {
            throw new ArgumentException("Gehalt muss größer 0 sein.");
        }
        
        Gehalt = gehalt;
    }
    
    
    public override decimal Monatslohn()
    {
        return Gehalt;
    }
}