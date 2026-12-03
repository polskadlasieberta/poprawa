Console.WriteLine("Ile wygenerować losowań?");
Random rnd = new Random();

if (!int.TryParse(Console.ReadLine(), out int liczbaZestawow) || liczbaZestawow <= 0)
{
    Console.WriteLine("Podaj prawidłową dodatnią liczbę.");
    return;
}

Console.WriteLine("Zestawy wygenerowanych liczb: ");
int[] liczby = new int[49];

for (int i = 0; i < liczbaZestawow; i++)
{
    Console.Write("Losowanie " + (i + 1) + ": ");
    for (int j = 0; j < 6; j++)
    {
        int liczba = rnd.Next(1, 50);
        Console.Write(liczba + " ");
        liczby[liczba - 1]++;
    }

    Console.WriteLine();
}

WyswietlStatystyki(liczby);
void WyswietlStatystyki(int[] liczby)
{
    for (int i = 0; i < liczby.Length; i++)
    {
        Console.WriteLine("Liczba " + (i + 1) + " wylosowana " + liczby[i] + " razy.");
    }
}