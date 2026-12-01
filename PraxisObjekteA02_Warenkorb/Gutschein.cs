namespace PraxisObjekteA02_Warenkorb;

public class Gutschein
{
    public string Code { get; }
    public int Prozent { get; }
    
    public Gutschein(string code, int prozent)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code darf nicht leer sein!");
        }

        if (prozent < 1 || prozent > 100)
        {
            throw new ArgumentException("Prozent muss zwischen 1 und 100 liegen!");
        }

        Code = code;
        Prozent = prozent;
    }
}