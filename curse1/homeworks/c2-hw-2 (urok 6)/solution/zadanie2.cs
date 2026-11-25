Console.Write("Введи число номер 1, чтобы вычислить ср.арифметическое!: ");
double chislo1 = double.Parse(Console.ReadLine());
Console.Write("Введи число номер 2, чтобы вычислить ср.арифметическое!: ");
double chislo2 = double.Parse(Console.ReadLine());
Console.Write("Введи число номер 3, чтобы вычислить ср.арифметическое!: ");
double chislo3 = double.Parse(Console.ReadLine());
double average = (chislo1 + chislo2 + chislo3) / 3;
Console.WriteLine("Среднее арифметическое трёх чисел равно...: " + average);
// Блин я программист