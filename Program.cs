class Program
{
    static void Main()
    {
        //--1--//

        Console.WriteLine(TemperatureConverter.CelsiusToFahrenheit(0));
        Console.WriteLine(TemperatureConverter.CelsiusToFahrenheit(100));
        Console.WriteLine(TemperatureConverter.FahrenheitToCelsius(32));
        Console.WriteLine(TemperatureConverter.CelsiusToKelvin(25));

        //--2--//

        string name = "Ali Valiyev";
        string course = "C# Course";

        Console.WriteLine(((string)null).IsBlank());
        Console.WriteLine("   ".IsBlank());
        Console.WriteLine(course.RemoveSpaces());
        Console.WriteLine(name.ToInitials());

        //--3--//

        List<int> empty = new List<int>();
        List<int> numbers = new List<int> { 10, 20, 30 };
        List<int> values = new List<int> { 1, 2, 3, 4 };
        Console.WriteLine(empty.HasItems());
        Console.WriteLine(numbers.CountGreaterThan(15));
        Console.WriteLine(string.Join(", ", values.TakeFirst(2)));

        //--4--//
        List<Order> orders = new List<Order>//5 ta zakaz beriwga yaratamiz
        {
            new Order { Id = 1, Total = 150000, Status = "Paid" },
            new Order { Id = 2, Total = 500000, Status = "Pending" },
            new Order { Id = 3, Total = 1200000, Status = "Paid" },
            new Order { Id = 4, Total = 80000, Status = "Pending" },
            new Order { Id = 5, Total = 300000, Status = "Paid" }
        };
        Console.WriteLine("Paid summa:");
        Console.WriteLine(orders.PaidTotal().FormatTotal());//buyurtma summalari
        Console.WriteLine("Paid buyurtmalar:");

        foreach (Order order in orders.OnlyPaid())
        {
            Console.WriteLine($"ID: {order.Id} - {order.Total.FormatTotal()}");// zakazlar
        }

        Console.WriteLine("\nKatta buyurtmalar:");
        foreach (Order order in orders.LargeOrders())
        {
            Console.WriteLine($"ID: {order.Id} - {order.Total.FormatTotal()}"); //jirni zakazlar
        } 
    }
}
