Film wypozyczanyFilm = new();

Console.WriteLine("Stan początkowy obiektu:");
Console.WriteLine($"Tytuł: '{wypozyczanyFilm.PobierzTytul()}'");
Console.WriteLine($"Liczba wypożyczeń: {wypozyczanyFilm.PobierzLiczbeWypozyczen()}");

Console.WriteLine("\nTest metody ustawiającej tytuł:");
wypozyczanyFilm.UstawTytul("Matrix");
Console.WriteLine($"Ustawiony tytuł: {wypozyczanyFilm.PobierzTytul()}");

Console.WriteLine("\nTest inkrementacji liczby wypożyczeń:");
Console.WriteLine($"Przed inkrementacją: {wypozyczanyFilm.PobierzLiczbeWypozyczen()}");
wypozyczanyFilm.Inkrementuj();
Console.WriteLine($"Po inkrementacji: {wypozyczanyFilm.PobierzLiczbeWypozyczen()}");
class Film
{
    protected string tytul = string.Empty;
    protected int liczbaWypozyczen;

    public void UstawTytul(string nowyTytul) => tytul = nowyTytul.Length > 20 ? nowyTytul[..20] : nowyTytul;
    public string PobierzTytul() => tytul;
    public int PobierzLiczbeWypozyczen() => liczbaWypozyczen;
    public void Inkrementuj() => liczbaWypozyczen++;
}
