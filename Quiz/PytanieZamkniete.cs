
namespace Quiz;

internal class PytanieZamkniete : Pytanie
{
    private string odpowiedzA;
    private string odpowiedzB;
    private string odpowiedzC;
    private char poprawnaOdpowiedz;

    public PytanieZamkniete(string tresc, string nazwaPliku,
        string odpowiedzA, string odpowiedzB, string odpowiedzC,
        char poprawnaOdpowiedz) : base(tresc, nazwaPliku)
    {
        this.odpowiedzA = odpowiedzA;
        this.odpowiedzB = odpowiedzB;
        this.odpowiedzC = odpowiedzC;
        this.poprawnaOdpowiedz = poprawnaOdpowiedz;
    }
    public string PobierzOdpowiedzA()
    {
        return odpowiedzA;
    }
    public string PobierzOdpowiedzB()
    {
        return odpowiedzB;
    }
    public string PobierzOdpowiedzC()
    {
        return odpowiedzC;
    }
    public override bool SprawdzOdpowiedz(char odpowiedz)
    {
        czyPoprawna = false;
        if (odpowiedz == poprawnaOdpowiedz)
        {
            czyPoprawna = true;
        }
        return czyPoprawna;
    }
}
  

