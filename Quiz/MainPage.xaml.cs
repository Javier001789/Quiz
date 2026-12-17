namespace Quiz;

public partial class MainPage : ContentPage
{
    private List<PytanieZamkniete> pytania;
    private int numerPytania = 0;

    private int punkty = 0;

    public MainPage()
    {
        InitializeComponent();
        pytania = new List<PytanieZamkniete>
        {
            new PytanieZamkniete("Ktore to schronisko?", "zad1.jpg",
                "Na Rysiance", "Na Wielkiej Raczy", "Na Wielkiej Rycerzowej", 'B'),
            new PytanieZamkniete("Zwierzę na zdjęciu to", "zad2.jpg",
                "owczarek", "wilk", "kozica", 'A'),
            new PytanieZamkniete("W odali są widoczne", "zad3.jpg",
                "Himalaje", "Alpy", "Tatry", 'C'),
            new PytanieZamkniete("Co widać na horyzoncie?", "zad3.jpg",
                "Morze.", "Ośnieżone szczyty.", "Pustynię.", 'B')
        };

        PokazPytanie();
    }
    private void PokazPytanie()
    {
        PytanieZamkniete pytanie = pytania[numerPytania];

        ImgPytanie.Source = pytanie.PobierzNazwePliku();
        LblTresc.Text = pytanie.PobierzTresc();
        RadioA.Content = pytanie.PobierzOdpowiedzA();
        RadioB.Content = pytanie.PobierzOdpowiedzB();
        RadioC.Content = pytanie.PobierzOdpowiedzC();

        RadioA.IsChecked = false;
        RadioB.IsChecked = false;
        RadioC.IsChecked = false;
    }

    private void BtnDalej_Clicked(object sender, EventArgs e)
    {
        char wybrana = PobierzWybranaOdpowiedz();

        if (pytania[numerPytania].SprawdzOdpowiedz(wybrana))
        {
            punkty++;
        }

        numerPytania++;

        if (numerPytania >= pytania.Count)
        {
            numerPytania = 0;
            punkty = 0;
        }

        LblPunkty.Text = $"Punkty: {punkty}";
        PokazPytanie();
    }
    private char PobierzWybranaOdpowiedz()
    {
        if (RadioA.IsChecked)
        {
            return 'A';
        }
        if (RadioB.IsChecked)
        {
            return 'B';
        }
        if (RadioC.IsChecked)
        {
            return 'C';
        }
        return ' ';
    }
}