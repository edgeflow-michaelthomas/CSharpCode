namespace G05U03_LohnlisteErweitert;

public class Praktikant : Mitarbeiter
{
    public decimal Pauschale => 600m;
    public override string Art => "Praktikum";

    public Praktikant(string name) : base(name)
    {
    }

    public override decimal Monatslohn()
    {
        return Pauschale;
    }
}