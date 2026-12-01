Console.Write("Podaj liczbę: ");
int liczba = Convert.ToInt32(Console.ReadLine());

int liczbaCyfr = 0;
int sumaCyfr = 0;

while (liczba > 0)
{
    sumaCyfr += liczba % 10;
    liczbaCyfr++;
    liczba /= 10;
}
Console.WriteLine($"Liczba cyfr: {liczbaCyfr}");
Console.WriteLine($"Suma cyfr: {sumaCyfr}");