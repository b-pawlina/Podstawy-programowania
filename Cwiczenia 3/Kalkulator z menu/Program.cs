Console.Write("Podaj pierwszą liczbę: ");
double A = Convert.ToDouble(Console.ReadLine());

Console.Write("Podaj drugą liczbę: ");
double B = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("1 - Dodawanie 2 - Odejmowanie 3 - Mnożenie 4 - Dzielenie");
Console.Write("Wybierz operacje: ");
int wybor = Convert.ToInt32(Console.ReadLine());

if (wybor == 1)
{
   Console.WriteLine($"Wynik: {A + B}");
}
else if (wybor == 2)
{
    Console.WriteLine($"Wynik: {A - B}");
}
else if (wybor == 3)
{
    Console.WriteLine($"Wynik: {A * B}");
}
else if (wybor == 4)
{
    if (B == 0)
    {
        Console.WriteLine("Nie można dzielić przez 0!");
    }
    else
    {
            Console.WriteLine($"Wynik: {A / B}");
    }
}
else
{
    Console.WriteLine("Nieprawidłowy wybór operacji.");
}