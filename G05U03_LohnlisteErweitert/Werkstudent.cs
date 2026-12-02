namespace G05U03_LohnlisteErweitert;

public class Werkstudent : Stundenkraft
{
    public override string Art => "Werkstudent";

    public Werkstudent(string name, decimal stundensatz, int stunden)
        : base(name, stundensatz, stunden)
    {
        if (stunden > 80)
        {
            throw new ArgumentException("Werkstudenten arbeiten höchstes 80 Stunden im Monat.");
        }
    }
}