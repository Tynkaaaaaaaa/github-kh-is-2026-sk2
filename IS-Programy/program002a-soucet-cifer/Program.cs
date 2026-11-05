Console.Write("Zadej celé číslo: ");
int cislo = int.Parse(Console.ReadLine()!);

long n = Math.Abs((long)cislo);
int soucet = 0;
long soucin = 1;

do
{
    int cifra = (int)(n % 10);

    soucet += cifra;
    soucin *= cifra;

    n /= 10;
}
while (n > 0);

Console.WriteLine("Součet cifer: " + soucet);
Console.WriteLine("Součin cifer: " + soucin);
