using System;

class Program
{
    static void Statistika(params int[] sonlar)
    {
        int yigindi = 0;

        foreach (int s in sonlar)
            yigindi += s;

        double ortacha = (double)yigindi / sonlar.Length;

        Console.WriteLine($"Yig'indi: {yigindi}, O'rtacha: {ortacha}");
    }

    static void Almashtir(ref int a, ref int b)
    {
        int vaqtinchalik = a;
        a = b;
        b = vaqtinchalik;
    }

    static void MinMax(int[] massiv, out int min, out int max)
    {
        min = massiv[0];
        max = massiv[0];

        foreach (int m in massiv)
        {
            if (m < min)
                min = m;

            if (m > max)
                max = m;
        }
    }

    static void Main()
    {
        // Statistika
        Statistika(10, 20, 30, 40);

        // Almashtir
        int x = 5;
        int y = 10;

        Console.WriteLine($"\nAlmashtirishdan oldin: x={x}, y={y}");
        Almashtir(ref x, ref y);
        Console.WriteLine($"Almashtirishdan keyin: x={x}, y={y}");

        // MinMax
        int[] sonlar = { 8, 3, 15, 2, 10 };

        MinMax(sonlar, out int min, out int max);

        Console.WriteLine($"\nMin = {min}");
        Console.WriteLine($"Max = {max}");
    }
}
