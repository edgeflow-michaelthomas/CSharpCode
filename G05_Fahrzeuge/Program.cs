using G05_Fahrzeuge;

List<Fahrzeug> fahrzeuge = new List<Fahrzeug>();

Auto auto = new Auto("BMW", 5);
Cabrio cabrio = new Cabrio("Porsche", 2);
Fahrrad fahrrad = new Fahrrad("Pegasus", 26);
LKW lkw = new LKW("MAN", 35000);

fahrzeuge.Add(auto);
fahrzeuge.Add(cabrio);
fahrzeuge.Add(fahrrad);
fahrzeuge.Add(lkw);

fahrrad.Fahre(100);

foreach (Fahrzeug fahrzeug in fahrzeuge)
{
    if (fahrzeug is Cabrio cab)
    {
        cab.VerdeckOeffnen();
    }
    
    Console.WriteLine(fahrzeug);
    fahrzeug.Hupen();
    Console.WriteLine();
}
