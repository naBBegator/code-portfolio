//public class Movie
//{
//    public string Title { get; set; }
//    public string Genre { get; set; }
//    public double Rating { get; set; }
//    public Movie() : this("без названия", "неизвестен", 0)
//    {
//    }
//    public Movie(string title) : this(title, "неизвестен", 0)
//    {
//    }
//    public Movie(string title, string genre, double rating)
//    {
//        Title = title;
//        Genre = genre;
//        Rating = Math.Clamp(rating, 0, 10);
//    }

//    public void PrintInfo()
//    {
//        Console.WriteLine($"название: {Title}, жанр: {Genre}, рейтинг: {Rating}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        var m1 = new Movie();
//        var m2 = new Movie("Звездный десант");
//        var m3 = new Movie("Середина", "Фантастика", 8);

//        m1.PrintInfo();
//        m2.PrintInfo();
//        m3.PrintInfo();
//    }
//}



//public class Device
//{
//    public string Name { get; set; }

//    public void TurnOn()
//    {
//        Console.WriteLine("устройство включено");
//    }
//}
//public class Kettle : Device
//{
//    public void Boil()
//    {
//        Console.WriteLine("чайник кипятит воду");
//    }
//}
//public class Toaster : Device
//{
//    public void Toast()
//    {
//        Console.WriteLine("тостер поджаривает хлеб.");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        var kettle = new Kettle();
//        kettle.Name = "Redmond";
//        kettle.TurnOn();
//        kettle.Boil();

//        var toaster = new Toaster();
//        toaster.Name = "Brandrandom";
//        toaster.TurnOn();
//        toaster.Toast();
//    }
//}
