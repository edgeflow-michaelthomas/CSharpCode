namespace G05U01_Lohnliste;

public abstract class Mitarbeiter
{
    public string Name { get; }
    public abstract string Art { get; }

    public Mitarbeiter(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name muss ausgefüllt sein!");
        }

        Name = name;
    }
    public abstract decimal Monatslohn();

    public override string ToString()
    {
        return $"{Name,-8} {Art,-19} {Monatslohn(),11:C}";
    }
}