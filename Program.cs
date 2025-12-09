Console.WriteLine("-------Kalkulator BMI--------");
Console.WriteLine("podaj wage (w kg): ");
int waga =int.Parse(Console.ReadLine());
Console.WriteLine("Podaj wysokosc (w m)");
double wysokosc=double.Parse(Console.ReadLine());
double bmi=Math.Floor(waga/(wysokosc*wysokosc));

Console.WriteLine($"twoje BMI wychodzi: {bmi:F2}");
if (bmi < 18.5 )
{
    Console.WriteLine("Czyli Niedowaga, powinienes jest wiecej");
}
else if (18.5<=bmi && bmi <25) {
    Console.WriteLine("Czyli Waga poprawna, tak trzymaj");
}
else if (25<=bmi && bmi < 30)
{
    Console.WriteLine("Czyli Nadwaga, powinienes jest odrobine mniej");
}
else
{   
    Console.WriteLine("Czyli Otyłosc, powinienes pojsc na diete");
}