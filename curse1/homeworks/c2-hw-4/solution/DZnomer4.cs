//while (true)
//{
//    Console.Write("введите выражение (или exit): ");
//    string input = Console.ReadLine()!;

//    if (input == "exit")
//    {
//        Console.WriteLine("программа завершена");
//        break;
//    }

//    var p = input.Split(' ');
//    double a = double.Parse(p[0]), b = double.Parse(p[2]);

//    double res = p[1] switch
//    {
//        "+" => Add(a, b),
//        "-" => Subtract(a, b),
//        "*" => Multiply(a, b),
//        "/" => Divide(a, b),
//        _ => 0
//    };

//    Console.WriteLine($"результат: {res}");
//}

//double Add(double a, double b) => a + b;
//double Subtract(double a, double b) => a - b;
//double Multiply(double a, double b) => a * b;
//double Divide(double a, double b) => a / b;


//var phone = new Phone { Model = "Bobofon" };

//phone.Charge(30);
//Console.WriteLine($"заряд аккумулятора: {phone.Battery}%");

//phone.Use(10);
//Console.WriteLine($"заряд аккумулятора (низкий): {phone.Battery}%");

//class Phone
//{
//    public string Model { get; set; } = "";
//    public int Battery { get; private set; }

//    public void Charge(int amount) => Battery = Math.Min(100, Battery + amount);
//    public void Use(int amount) => Battery = Math.Max(0, Battery - amount);
//}
