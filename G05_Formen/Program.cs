using G05_Formen;

List<Rechteck> rechtecke = new List<Rechteck>();
rechtecke.Add(new Rechteck(4, 2.5));
rechtecke.Add(new Rechteck(3, 3));
rechtecke.Add(new Rechteck(0.5, 12));

foreach (Rechteck item in rechtecke)
{
    Console.WriteLine($"{item}");
    
    Rechteck itemSkaliert = item.Skaliere(2);
    Console.WriteLine($"{itemSkaliert}");
}

Rechteck r = new Rechteck(2 ,4);
Console.WriteLine(r.Umfang());