using PJNK2569_03.Services;

ICarService service = new CarService();

string menu;

do
{
    Console.WriteLine("\n===== CAR RENTAL MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Generate Car Data");
    Console.WriteLine("2. Display All Cars");
    Console.WriteLine("3. Add Car");
    Console.WriteLine("4. Edit Car");
    Console.WriteLine("5. Delete Car");
    Console.WriteLine("6. Rent Car");
    Console.WriteLine("7. Return Car");
    Console.WriteLine("8. Car Inventory Report");
    Console.WriteLine("9. Rental Summary Report");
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
            service.Create();
            break;

        case "4":
            service.Edit();
            break;

        case "5":
            service.Delete();
            break;

        case "6":
            service.Rent();
            break;

        case "7":
            service.Return();
            break;

        case "8":
            service.CarReport();
            break;

        case "9":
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