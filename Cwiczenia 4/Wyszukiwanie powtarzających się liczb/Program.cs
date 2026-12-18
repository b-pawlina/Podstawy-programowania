int[] tab = new int[12];

Console.WriteLine("Tablica:");
string[] tekst = Console.ReadLine().Split(' ');

if (tekst.Length != 12)
{
    Console.WriteLine("Błędna ilość liczb");
    return;
}

for (int i = 0; i < 12; i++)
{
    if (!int.TryParse(tekst[i], out tab[i]))
    {
        Console.WriteLine("");
        return;
    }
}

int[] ile = new int[12];
int ileUnikalnych = 0;

for (int i = 0; i < 12; i++)
{
    for (int j = 0; j < 12; j++)
        if (tab[j] == tab[i]) 
            ile[i]++;

    if (ile[i] == 1) 
        ileUnikalnych++;
}

Console.WriteLine("Powtarzające się liczby:");
for (int i = 0; i < 12; i++)
{
    if (ile[i] > 1)
    {
        Console.WriteLine($"{tab[i]} - {ile[i]} razy");

        for (int j = i + 1; j < 12; j++)
        {
            if (tab[j] == tab[i])
                ile[j] = 0;
        }
    }
}

Console.WriteLine($"Liczba unikalnych elementów: {ileUnikalnych}");

int[] unikalne = new int[ileUnikalnych];
int k = 0;
for (int i = 0; i < 12; i++)
{
    if (ile[i] == 1)
    {
        unikalne[k] = tab[i];
        k++;
    }
}

Console.WriteLine("Liczby występujące tylko raz:");
for (int i = 0; i < unikalne.Length; i++)
    Console.Write($"{unikalne[i]} ");