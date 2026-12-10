
namespace Quiz;

    public abstract class Pytanie
{
    protected string tresc;
    protected string nazwaPliku;
    protected bool czyPoprawna;

    public Pytanie(string tresc, string nazwaPliku)
    {
        this.tresc = tresc;
        this.nazwaPliku = nazwaPliku;
        czyPoprawna = false;
    }

    public string PobierzTresc()
    {
        return tresc;
    }


    public string PobierzNazwePliku()
    {
        return nazwaPliku;
    }
    public abstract bool SprawdzOdpowiedz(char odpowiedz);

}
