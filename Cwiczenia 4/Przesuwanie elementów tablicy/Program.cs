int[] tab = new int[8];

Console.WriteLine("Tablica początkowa:");
string[] tekst = Console.ReadLine().Split(' ');

if (tekst.Length != 8)
{
    Console.WriteLine("Błędna ilość liczb");
    return;
}

for (int i = 0; i < 8; i++)
{
    if (!int.TryParse(tekst[i], out tab[i]))
    {
        Console.WriteLine("Podano tekst a nie liczby");
        return;
    }
}

int ostatni = tab[7];

for (int i = 7; i > 0; i--)
{
    tab[i] = tab[i - 1];
}

tab[0] = ostatni;

Console.WriteLine("Tablica po przesunięciu:");
for (int i = 0; i < 8; i++)
{
    Console.Write($"{tab[i]} ");
}