
Console.Write("Parolni kiriting: ");
string parol = Console.ReadLine();
bool kattaBor = false, kichikBor = false, raqamBor = false;
foreach (char c in parol)
{
 if (char.IsUpper(c)) kattaBor = true;
 if (char.IsLower(c)) kichikBor = true;
 if (char.IsDigit(c)) raqamBor = true;
}
Console.WriteLine($"Uzunlik: {parol.Length}");
Console.WriteLine($"Katta harf bor: {kattaBor}");
Console.WriteLine($"Kichik harf bor: {kichikBor}");
Console.WriteLine($"Raqam bor: {raqamBor}");
if (kattaBor && kichikBor && raqamBor && parol.Length >= 8)
 Console.WriteLine("Parol KUCHLI!");
else
 Console.WriteLine("Parol ZAIF!");
