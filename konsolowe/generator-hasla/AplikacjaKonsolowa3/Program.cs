class Program
{
    static void Main(string[] args)
    {
        int liczba1 = 12;
        int liczba2 = 18;
        Nieoptymalny(liczba1, liczba2);
        Optymalny(liczba1, liczba2);
    }

    static void Nieoptymalny(int a, int b)
    {
        int liczba1 = a;
        int liczba2 = b;

        do
        {
            if (a > b)
            {
                a = a - b;
            }
            if (a < b)
            {
                b = b - a;
            }
        }
        while (a != b);

        Console.WriteLine("NWD(" + liczba1 + ";" + liczba2 + ") = " + a);
    }
    static void Optymalny(int a, int b)
    {
        int liczba1 = a;
        int liczba2 = b;
        int r;
        if (a > b)
        {
            do
            {
                r = a % b;
                a = b;
                b = r;
            }
            while (r != 0);

            Console.WriteLine("NWD(" + liczba1 + ";" + liczba2 + ") = " + a);
        }
        else
        {
            do
            {
                r = b % a;
                b = a;
                a = r;
            }
            while (r != 0);

            Console.WriteLine("NWD(" + liczba1 + ";" + liczba2 + ") = " + b);
        }
    }
}