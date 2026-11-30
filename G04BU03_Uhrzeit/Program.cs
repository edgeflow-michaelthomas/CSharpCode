using G04BU03_Uhrzeit;

var start = new Uhrzeit(8, 5);
var mittag = new Uhrzeit(12, 0);
Console.WriteLine($"{start.AlsText()} ist Minute {start.MinutenSeitMitternacht} des Tages");
Console.WriteLine($"{start.AlsText()} + 90 min = {start.PlusMinuten(90).AlsText()}");
Console.WriteLine($"{start.AlsText()} - 30 min = {start.PlusMinuten(-30).AlsText()}");
Console.WriteLine($"23:50 + 20 min = {new Uhrzeit(23, 50).PlusMinuten(20).AlsText()}");
Console.WriteLine($"00:10 - 20 min = {new Uhrzeit(0, 10).PlusMinuten(-20).AlsText()}");
Console.WriteLine($"{start.AlsText()} vor {mittag.AlsText()}? {start.IstVor(mittag)}");
Console.WriteLine($"Minuten bis Mittag: {start.MinutenBis(mittag)}");
Console.WriteLine($"start unverändert: {start.AlsText()}");
try
{
    new Uhrzeit(24, 0);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Fehler: {ex.Message}");
}


// Erwartete Ausgabe:

// 08:05 ist Minute 485 des Tages
// 08:05 + 90 min = 09:35
// 08:05 - 30 min = 07:35
// 23:50 + 20 min = 00:10
// 00:10 - 20 min = 23:50
// 08:05 vor 12:00? True
// Minuten bis Mittag: 235
// start unverändert: 08:05
// Fehler: Die Stunde muss zwischen 0 und 23 liegen.