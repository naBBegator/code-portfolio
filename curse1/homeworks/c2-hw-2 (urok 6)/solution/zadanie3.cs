Console.WriteLine("Ты в калькуляторе. Введи числа: ");
double chislo1 = double.Parse(Console.ReadLine());
double chislo2 = double.Parse(Console.ReadLine());
double sum = chislo1 + chislo2;
double prod = chislo1 * chislo2;
double div = chislo1 / chislo2;
double diff = chislo1 - chislo2;
Console.WriteLine("Сложение: " + sum);
Console.WriteLine("Умножение: " + prod);
Console.WriteLine("Деление: " + div);
Console.WriteLine("Вычитание: " + diff);
// аааа