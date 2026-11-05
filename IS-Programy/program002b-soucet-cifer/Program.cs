Console.Write("Zadej celé číslo: ");
string cislo = Console.ReadLine()!;

int soucet = 0;
long soucin = 1;

foreach (char znak in cislo)
{
    if (char.IsDigit(znak))
    {
        int cifra = znak - '0';

        soucet += cifra;
        soucin *= cifra;
    }
}

Console.WriteLine("Součet cifer: " + soucet);