using PJNK2569_02.Services;

ISportService sp = new SportService();

string menu;

do
{
    Console.WriteLine("\nSPORTS FACILITY MANAGEMENT SYSTEM");
    Console.WriteLine(new string('-', 40));

    Console.WriteLine("1. Generate Sport Data");
    Console.WriteLine("2. Display All Sports");
    Console.WriteLine("3. Add Sport");
    Console.WriteLine("4. Edit Sport");
    Console.WriteLine("5. Delete Sport");
    Console.WriteLine("6. Generate Customer Transactions");
    Console.WriteLine("7. Sport Report");
    Console.WriteLine("8. Transaction Summary Report");
    Console.WriteLine("0. Exit");

    Console.WriteLine(new string('-', 40));
    Console.Write("Select Menu : ");

    menu = Console.ReadLine() ?? "";

    switch (menu)
    {
        case "1":
            sp.Generate();
            break;

        case "2":
            sp.Display();
            break;

        case "3":
            sp.Create();
            break;

        case "4":
            sp.Edit();
            break;

        case "5":
            sp.Delete();
            break;

        case "6":
            sp.GenerateTransactions();
            break;

        case "7":
            sp.SportReport();
            break;

        case "8":
            sp.TransactionReport();
            break;

        case "0":
            Console.WriteLine("Goodbye");
            break;

        default:
            Console.WriteLine("Invalid Menu");
            break;
    }

} while (menu != "0");