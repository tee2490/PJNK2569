using PJNK2569_04.Services;

IBakeryService service = new BakeryService();

string menu;

do
{
    Console.WriteLine("\n===== Bakery Shop Management System =====");
    Console.WriteLine("1. Generate Bakery Data");
    Console.WriteLine("2. Display All Products");
    Console.WriteLine("3. Bakery Report");
    Console.WriteLine("4. Generate Customer Orders");
    Console.WriteLine("5. Sales Summary Report");
    Console.WriteLine("0. Exit");
    Console.Write("Select Menu : ");

    menu = Console.ReadLine() ?? "";

    switch (menu)
    {
        case "1":
            service.Mock();
            break;

        case "2":
            service.Display();
            break;

        case "3":
            service.Report();
            break;

        case "4":
            service.CreateOrders();
            break;

        case "5":
            service.SalesReport();
            break;

        case "0":
            Console.WriteLine("Goodbye");
            break;

        default:
            Console.WriteLine("Invalid Menu");
            break;
    }

} while (menu != "0");