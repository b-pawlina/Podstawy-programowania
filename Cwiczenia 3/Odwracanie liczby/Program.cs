Console.Write("Podaj liczbę: ");
int liczba = Convert.ToInt32(Console.ReadLine());

Console.Write("Liczba odwrotna: ");

while (liczba > 0)
{
    Console.Write(liczba % 10);
    liczba /= 10;
}