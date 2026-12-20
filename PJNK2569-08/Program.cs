using PJNK2569_08.Services;

IEquipmentService service = new EquipmentService();

string menu;

do
{
    Console.WriteLine("\n===== SPORTS EQUIPMENT RENTAL SYSTEM =====");
    Console.WriteLine("1. Generate Equipment");
    Console.WriteLine("2. Display Equipment");
    Console.WriteLine("3. Equipment Summary");
    Console.WriteLine("4. Generate and Display Rentals");
    Console.WriteLine("5. Rental Summary");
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
            service.EquipmentReport();
            break;

        case "4":
            service.Rent();
            break;

        case "5":
            service.RentalReport();
            break;

        case "0":
            Console.WriteLine("Goodbye.");
            break;

        default:
            Console.WriteLine("Invalid Menu.");
            break;
    }

} while (menu != "0");