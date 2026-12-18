using PJNK2569_05.Services;

IBicycleService service = new BicycleService();

string menu;

do
{
    Console.WriteLine("\n===== Bicycle Rental Management System =====");
    Console.WriteLine("1. Generate Bicycle Data");
    Console.WriteLine("2. Display All Bicycles");
    Console.WriteLine("3. Bicycle Report");
    Console.WriteLine("4. Generate Customer Rentals");
    Console.WriteLine("5. Rental Summary Report");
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
            service.CreateRentals();
            break;

        case "5":
            service.RentalReport();
            break;

        case "0":
            Console.WriteLine("Goodbye");
            break;

        default:
            Console.WriteLine("Invalid Menu");
            break;
    }

} while (menu != "0");