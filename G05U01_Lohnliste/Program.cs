using G05U01_Lohnliste;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var belegschaft = new List<Mitarbeiter>
{
    new Angestellter("Kim", 3850m),
    new Stundenkraft("Sam", 18.50m, 64),
    new Azubi("Jo", 2),
    new Angestellter("Mika", 4200m),
};

decimal summe = 0;
foreach (var m in belegschaft)
{
    Console.WriteLine(m);
    summe += m.Monatslohn();
}

Console.WriteLine(new string('-', 40));
Console.WriteLine($"{"Summe", -26}{summe,14:C}");


// Erwartete Ausgabe:

// Kim     Angestellt            3.850,00 €
// Sam     Stunden (64 h)        1.184,00 €
// Jo      Azubi (2. Jahr)       1.150,00 €
// Mika    Angestellt            4.200,00 €
// ----------------------------------------
// Summe                        10.384,00 €