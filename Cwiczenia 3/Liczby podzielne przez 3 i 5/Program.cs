Console.Write("Podaj N: ");
int liczba = Convert.ToInt32(Console.ReadLine());

string przez3 = "Podzielne przez 3: ";
string przez5 = "Podzielne przez 5: ";
string przez3i5 = "Podzielne przez 3 i 5: ";

for  (int i = 1; i <= liczba; i++)
{
    if (i % 3 == 0)
    {
        przez3 += $"{i} ";
    }
    if (i % 5 == 0)
    {
        przez5 += $"{i} ";
    }
    if (i % 3 == 0 && i % 5 == 0)
    {
        przez3i5 += $"{i} ";
    }
}
Console.WriteLine(przez3);
Console.WriteLine(przez5);
Console.WriteLine(przez3i5);