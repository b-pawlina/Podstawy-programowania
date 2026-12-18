int[] tab = new int[10];

Console.WriteLine("Tablica:");
string[] tekst = Console.ReadLine().Split(' ');

if (tekst.Length != 10)
{
    Console.WriteLine("Błędna ilość liczb");
    return;
}

for (int i = 0; i < 10; i++)
{
    if (!int.TryParse(tekst[i], out tab[i]))
    {
        Console.WriteLine("Podano tekst a nie liczby");
        return;
    }
}

Console.WriteLine("Tablica przed sortowaniem:");
for (int i = 0; i < 10; i++)
{
    Console.Write($"{tab[i]} ");
}

for (int i = 0; i < 9; i++)
{
    for (int j = 0; j < 9; j++)
    {
        if (tab[j] > tab[j + 1])
        {
            int temp = tab[j];
            tab[j] = tab[j + 1];
            tab[j + 1] = temp;
        }
    }
}

Console.WriteLine("\nTablica po sortowaniu rosnącym:");
for (int i = 0; i < 10; i++)
{
    Console.Write($"{tab[i]} ");
}

for (int i = 0; i < 9; i++)
{
    for (int j = 0; j < 9; j++)
    {
        if (tab[j] < tab[j + 1])
        {
            int temp = tab[j];
            tab[j] = tab[j + 1];
            tab[j + 1] = temp;
        }
    }
}

Console.WriteLine("\nTablica po sortowaniu malejącym:");
for (int i = 0; i < 10; i++)
{
    Console.Write($"{tab[i]} ");
}