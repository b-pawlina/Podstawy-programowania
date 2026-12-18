int[] tab = new int[10];

Console.WriteLine("Podaj 10 liczb (oddzielone spacją):");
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

Console.WriteLine("Elementy tablicy:");
for (int i = 0; i < 10; i++)
{
    Console.Write($"{tab[i]} ");
}

int suma = 0;
int max = tab[0];
int min = tab[0];
int indeksMax = 0;

for (int i = 0; i < 10; i++)
{
    suma += tab[i];

    if (tab[i] > max)
    {
        max = tab[i];
        indeksMax = i;
    }

    if (tab[i] < min)
    {
        min = tab[i];
    }
}

double srednia = suma / 10.0;

Console.WriteLine($"\nSuma: {suma}");
Console.WriteLine($"Średnia: {srednia}");
Console.WriteLine($"Największa liczba: {max}");
Console.WriteLine($"Najmniejsza liczba: {min}");
Console.WriteLine($"Indeks największej liczby: {indeksMax}");
Console.WriteLine("Liczby większe od średniej:");

for (int i = 0; i < 10; i++)
{
    if (tab[i] > srednia)
    {
        Console.Write($"{tab[i]} ");
    }
}