using PJNK2569_01.Services;

IBeverageService bs = new BeverageService();

while (true)
{
    Console.WriteLine("\nBEVERAGE SHOP MANAGEMENT SYSTEM");

    Console.WriteLine("1. Generate Beverage Data");
    Console.WriteLine("2. Display All Beverages");
    Console.WriteLine("3. Beverage Report");
    Console.WriteLine("4. Generate Customer Orders");
    Console.WriteLine("5. Sales Summary Report");
    Console.WriteLine("0. Exit");

    Console.Write("Select Menu : ");

    var menu = Console.ReadLine();

    switch (menu)
    {
        case "1":
            bs.Generate();
            break;

        case "2":
            bs.Display();
            break;

        case "3":
            bs.BeverageReport();
            break;

        case "4":
            bs.GenerateOrders();
            break;

        case "5":
            bs.SalesReport();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid Menu");
            break;
    }
}