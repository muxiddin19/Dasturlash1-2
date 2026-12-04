
using System;
					
public class Program
{
	public static void Main()
	{
		Console.Write("Parolni kiriting: ");
string parol = Console.ReadLine();

bool kattaBor = false;
bool kichikBor = false;
bool raqamBor = false;
bool maxsusBelgiBor = false;

foreach (char c in parol)
{
    if (char.IsUpper(c))
        kattaBor = true;

    if (char.IsLower(c))
        kichikBor = true;

    if (char.IsDigit(c))
        raqamBor = true;

    if (!char.IsLetterOrDigit(c))
        maxsusBelgiBor = true;
}

Console.WriteLine($"Uzunlik: {parol.Length}");
Console.WriteLine($"Katta harf bor: {kattaBor}");
Console.WriteLine($"Kichik harf bor: {kichikBor}");
Console.WriteLine($"Raqam bor: {raqamBor}");
Console.WriteLine($"Maxsus belgi bor: {maxsusBelgiBor}");

if (kattaBor && kichikBor && raqamBor && maxsusBelgiBor && parol.Length >= 8)
    Console.WriteLine("Parol KUCHLI!");
else
    Console.WriteLine("Parol ZAIF!");
	}
}
