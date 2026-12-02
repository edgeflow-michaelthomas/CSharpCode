using G05U03_LohnlisteErweitert;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var belegschaft = new List<Mitarbeiter>
{
    new Angestellter("Kim", 3850m),
    new Stundenkraft("Sam", 18.50m, 64),
    new Azubi("Jo", 2),
    new Angestellter("Mika", 4200m),
    new Werkstudent("Lena", 16m, 70),
    new Praktikant("Tom")
};

decimal summe = 0;
foreach (var m in belegschaft)
{
    Console.WriteLine(m);
    summe += m.Monatslohn();
}

Console.WriteLine(new string('-', 40));
Console.WriteLine($"{"Summe", -26}{summe,14:C}");

try
{
    new Werkstudent("Ben", 16m, 90);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Fehler: {ex.Message}");
}

// Erwartete Ausgabe:

// Kim     Angestellt            3.850,00 €
// Sam     Stunden (64 h)        1.184,00 €
// Jo      Azubi (2. Jahr)       1.150,00 €
// Mika    Angestellt            4.200,00 €
// Lena    Werkstudent           1.120,00 €
// Tom     Praktikum               600,00 €
// ----------------------------------------
// Summe                        12.104,00 €
// Fehler: Werkstudenten arbeiten höchstens 80 Stunden im Monat.