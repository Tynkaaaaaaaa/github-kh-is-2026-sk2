string again = "a";

while (again.ToLower() == "a")
{ //začátek cyklu
Console.Clear();

Console.WriteLine("***********************************");
Console.WriteLine("********** Výpis z řady ***********");
Console.WriteLine("***********************************");
Console.WriteLine("******** Kristýna Húsková *********");
Console.WriteLine("***********************************");
Console.WriteLine();

//Sem se bude zadávat algoritmus
Console.WriteLine("Zadejte první číslo řady(kladné celé číslo): ");
int first;

while(!int.TryParse(Console.ReadLine(), out first) || first < 0)
{
    Console.WriteLine("Zadejte celé číslo znovu: ");
}

Console.WriteLine("Zadejte poslední číslo řady: ");
int last;
while (!int.TryParse(Console.ReadLine(), out last))
{
    Console.WriteLine("Nezadali jste celé číslo. Zadejte celé číslo znovu: ");
}
Console.WriteLine("Zadejte diferenci: ");
int step;

while (!int.TryParse(Console.ReadLine(), out step) || step <= 0);
{
    Console.WriteLine("Zadejte celé číslo větší než 0 znovu: ");
}
Console.WriteLine();
Console.WriteLine("================================");
Console.WriteLine($"První číslo řady: {first}");
Console.WriteLine($"Poslední číslo řady: {last}");
Console.WriteLine($"Diferenci: {step}");
Console.WriteLine("================================"); 

Console.WriteLine("Vizuální schodiště (výpis z řady): ");
if (first<=last)
{
 int current = first;
 while (current <= last)
    {
       string blocks = new string('#', current);
       Console.WriteLine($" {current, 4} | {blocks}");
        current = current + step;
    }

}
else
    {
        Console.WriteLine("První číslo je větší než poslední. Tento program umí vykreslit pouze vzestupné schodiště.");
    }



Console.Write("Chcete program spustit znovu? (a/n): ");
again = Console.ReadLine() ?? "";
}
