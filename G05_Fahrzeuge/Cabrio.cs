namespace G05_Fahrzeuge;

public class Cabrio : Auto
{
    public bool VerdeckOffen { get; private set; } 
    
    public Cabrio(string marke, int anzahlTueren, bool verdeckOffen = false) 
        : base(marke, anzahlTueren)
    {
        VerdeckOffen = verdeckOffen;
    }

    public void VerdeckOeffnen()
    {
        VerdeckOffen = true;
    }
    
    public void VerdeckSchliessen()
    {
        VerdeckOffen = false;
    }
    
    
}