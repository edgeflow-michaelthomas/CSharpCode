using PraxisObjekteA01a;

var ritter = new Spielfigur("Ritter", 100);
ritter.SetLeben(ritter.GetLeben() - 30);
Console.WriteLine($"{ritter.GetName()}: {ritter.GetLeben()}/{ritter.GetMaxLeben()}");
ritter.SetLeben(500);
Console.WriteLine($"{ritter.GetName()}: {ritter.GetLeben()}/{ritter.GetMaxLeben()}");
ritter.SetLeben(-20);
Console.WriteLine($"{ritter.GetName()}: {ritter.GetLeben()}/{ritter.GetMaxLeben()}");

// Erwartete Ausgabe

// Ritter: 70/100
// Ritter: 100/100
// Ritter: 0/100