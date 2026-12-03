class Program
{
    static void Main(string[] args)
    {
        Liczby liczby = new Liczby(100);
        liczby.Wyswietl();
        liczby.Szukaj(1);
        liczby.nieparzyste();
        liczby.srednia();
    }

    class Liczby
    {
        private int[] tablica;

        public Liczby(int r)
        {
            Random rnd = new Random();
            tablica = new int[r];

            for (int i = 0; i < tablica.Length; i++)
            {
                tablica[i] = rnd.Next(1, 100);
            }
        }

        public void Wyswietl()
        {
            int index;
            for (int i = 0; i < tablica.Length; i++)
            {
                index = i + 1;
                Console.WriteLine(index + ":" + tablica[i]);
            }
        }
        public int Szukaj(int szukana)
        {
            int index;
            for (int i = 0; i < tablica.Length; i++)
            {
                if (tablica[i] == szukana)
                {
                    index = i + 1;
                    Console.WriteLine("");
                    Console.WriteLine(index);
                    Console.WriteLine("");
                    return i;
                }
            }

            return -1;
        }

        public void nieparzyste()
        {
            int licznik = 0;
            Console.WriteLine("Liczby nieparzyste:");
            for (int i = 0; i < tablica.Length; i++)
            {
                if (tablica[i] % 2 != 0)
                {
                    licznik++;
                    Console.WriteLine(tablica[i]);
                }
            }
            Console.WriteLine("Razem nieparzystych: " + licznik);
        }

        public void srednia()
        {
            int suma = 0;
            for (int i = 0; i < tablica.Length; i++)
            {
                suma += tablica[i];
            }
            double srednia = (double)suma / tablica.Length;
            Console.WriteLine("Srednia: " + srednia);
        }
    }
}