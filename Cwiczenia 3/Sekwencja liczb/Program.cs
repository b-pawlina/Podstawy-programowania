Console.Write("Podaj N: ");
int N = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= N; i++)
{
    int wynik = i * i;
    Console.WriteLine($"{i} - kwadrat: {wynik}");
}