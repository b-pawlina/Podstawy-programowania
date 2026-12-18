int[,] tab = new int[4, 4];

Console.WriteLine("Tablica:");
string[] tekst = Console.ReadLine().Split(' ');
int k = 0;

if (tekst.Length != 16)
{
    Console.WriteLine("Błędna ilość liczb");
    return;
}

for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        if (!int.TryParse(tekst[k], out tab[i, j]))
        {
            Console.WriteLine("Podano tekst a nie liczby");
            return;
        }
        k++;
    }
}

Console.WriteLine("Tablica:");
for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        Console.Write(tab[i, j] + "\t");
    }
    Console.WriteLine();
}

int suma = 0;
int max = tab[0, 0];
int parzyste = 0;
int nieparzyste = 0;

for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        suma += tab[i, j];

        if (tab[i, j] > max)
            max = tab[i, j];

        if (tab[i, j] % 2 == 0)
            parzyste++;
        else
            nieparzyste++;
    }
}

Console.WriteLine($"Suma wszystkich elementów: {suma}");

for (int i = 0; i < 4; i++)
{
    int sumaWiersza = 0;
    for (int j = 0; j < 4; j++)
    {
        sumaWiersza += tab[i, j];
    }
    Console.WriteLine($"Suma wiersza {(i + 1)}: {sumaWiersza}");
}

for (int j = 0; j < 4; j++)
{
    int sumaKolumny = 0;
    for (int i = 0; i < 4; i++)
    {
        sumaKolumny += tab[i, j];
    }
    Console.WriteLine($"Suma kolumny {(j + 1)}: {sumaKolumny}");
}

Console.WriteLine($"Największy element: {max}");
Console.WriteLine($"Parzyste: {parzyste}");
Console.WriteLine($"Nieparzyste: {nieparzyste}");