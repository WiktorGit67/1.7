using System;

class Gra
{
    // Pola (wlasciwosci)
    public string tytul;
    public string gatunek;
    public string platforma;
    public int rokWydania;
    public string producent;
    public string opis;

    private bool czyRozpoczeta;
    private bool czyUkonczona;

    // Konstruktor
    public Gra(string tytul, string gatunek, string platforma, int rokWydania, string producent, string opis)
    {
        this.tytul = tytul;
        this.gatunek = gatunek;
        this.platforma = platforma;
        this.rokWydania = rokWydania;
        this.producent = producent;
        this.opis = opis;

        czyRozpoczeta = false;
        czyUkonczona = false;
    }

    // Metody

    public void Zagraj()
    {
        czyRozpoczeta = true;
        Console.WriteLine("Uruchomiono gre: " + tytul);
    }

    public void ZapiszStanGry()
    {
        if (czyRozpoczeta)
        {
            Console.WriteLine("Stan gry zostal zapisany.");
        }
        else
        {
            Console.WriteLine("Nie mozna zapisac gry, bo nie zostala uruchomiona.");
        }
    }

    public void WczytajStanGry()
    {
        Console.WriteLine("Wczytano zapisany stan gry.");
    }

    public void UkonczGre()
    {
        if (czyRozpoczeta)
        {
            czyUkonczona = true;
            Console.WriteLine("Gra zostala ukonczona!");
        }
        else
        {
            Console.WriteLine("Najpierw musisz uruchomic gre.");
        }
    }
}