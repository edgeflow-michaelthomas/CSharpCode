namespace G05_Formen;

public class Form
{
    public virtual double Flaeche()
    {
        return 0;
    }
    
    public virtual double Umfang()
    {
        return 0;
    }
    
    public virtual Form Skaliere(double faktor)
    {
        return new Form();
    }
}
