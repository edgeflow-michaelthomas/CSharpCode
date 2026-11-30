using G04BU02_Thermostat;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var bad = new Thermostat("Bad");
for (int i = 0; i < 25; i++)
{
    bad.Hoeher();
}
Console.WriteLine(bad.Anzeige());
Console.WriteLine($"Einstellen auf 22: {bad.Einstellen(22)}");
Console.WriteLine($"Einstellen auf 80: {bad.Einstellen(80)}");
Console.WriteLine(bad.Anzeige());

var flur = new Thermostat(" Flur ");
for (int i = 0; i < 40; i++)
{
    flur.Tiefer();
}
Console.WriteLine(flur.Anzeige());
Console.WriteLine($"Frostschutz: {flur.IstFrostschutz}");
Console.WriteLine($"Noch tiefer möglich? {flur.Tiefer()}");

try
{
    new Thermostat(" ");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Fehler: {ex.Message}");
}

//Erwartete Ausgabe:

// Bad: 30,0 °C
// Einstellen auf 22: True
// Einstellen auf 80: False
// Bad: 22,0 °C
// Flur: 5,0 °C
// Frostschutz: True
// Noch tiefer möglich? False
// Fehler: Der Raum darf nicht leer sein.