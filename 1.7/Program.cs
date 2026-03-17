class Program
{
    static void Main(string[] args)
    {
        Gra gra1 = new Gra(
            "Wiedzmin 3",
            "RPG",
            "PC",
            2015,
            "CD Projekt Red",
            "Gra RPG z otwartym swiatem o przygodach Geralta."
        );

        gra1.Zagraj();
        gra1.ZapiszStanGry();
        gra1.WczytajStanGry();
        gra1.UkonczGre();
    }
}