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
Console.Write("Chcete program sputit znovu? (a/n): ");
again = Console.ReadLine() ?? "";
}