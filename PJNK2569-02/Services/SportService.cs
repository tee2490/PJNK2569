using PJNK2569_02.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_02.Services
{
    public class SportService : ISportService
    {
        public List<Sport> Sports { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();

        private static readonly Random Rnd = new();

        public void Generate()
        {
            Sports.Clear();

            var count = Rnd.Next(10, 21);

            for (int i = 1; i <= count; i++)
            {
                var sport = new Sport
                {
                    Id = $"S{i:00}",
                    Type = (SportTypes)Rnd.Next(4),
                    Zone = (Zones)Rnd.Next(3)
                };

                Sports.Add(sport);
            }
        }

        public void Display()
        {
            Console.WriteLine("\nSport Information");
            Console.WriteLine(new string('-', 65));

            Console.WriteLine($"{"ID",-8} {"Name",-15} " +
                              $"{"Type",-15} {"Zone",-8} {"Rate",10}");

            Console.WriteLine(new string('-', 65));

            foreach (var sport in Sports.OrderBy(s => s.Id))
            {
                Console.WriteLine($"{sport.Id,-8} {sport.Name,-15} " +
                                  $"{sport.Type,-15} {sport.Zone,-8} " +
                                  $"{sport.Rate,10:N2}");
            }

            Console.WriteLine(new string('-', 65));
            Console.WriteLine($"Total : {Sports.Count}");
        }

        public void Create()
        {
            Console.Write("\nEnter ID : ");
            var id = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (id.Length != 3 || id[0] != 'S' ||
                !int.TryParse(id.Substring(1), out var number) ||
                number < 1 || number > 99 ||
                id != $"S{number:00}")
            {
                Console.WriteLine("Invalid ID");
                return;
            }

            if (Sports.Any(s => s.Id == id))
            {
                Console.WriteLine("Duplicate ID");
                return;
            }

            Console.WriteLine("0. Football");
            Console.WriteLine("1. Badminton");
            Console.WriteLine("2. Tennis");
            Console.WriteLine("3. Basketball");
            Console.Write("Select Type : ");

            if (!Enum.TryParse<SportTypes>(Console.ReadLine(), out var type) ||
                !Enum.IsDefined(type))
            {
                Console.WriteLine("Invalid Type");
                return;
            }

            Console.Write("Enter Zone (A, B, C) : ");

            if (!Enum.TryParse<Zones>(Console.ReadLine(), true, out var zone) ||
                !Enum.IsDefined(zone))
            {
                Console.WriteLine("Invalid Zone");
                return;
            }

            var sport = new Sport
            {
                Id = id,
                Type = type,
                Zone = zone
            };

            Sports.Add(sport);

            Console.WriteLine("Add Sport Successfully");
        }

        public void Edit()
        {
            Console.Write("\nEnter ID : ");
            var id = (Console.ReadLine() ?? "").Trim().ToUpper();

            var sport = Sports.Find(s => s.Id == id);

            if (sport == null)
            {
                Console.WriteLine("Sport Not Found");
                return;
            }

            Console.WriteLine($"Current Type : {sport.Type}");
            Console.WriteLine($"Current Zone : {sport.Zone}");
            Console.WriteLine($"Current Rate : {sport.Rate:N2}");

            Console.WriteLine("\n0. Football");
            Console.WriteLine("1. Badminton");
            Console.WriteLine("2. Tennis");
            Console.WriteLine("3. Basketball");
            Console.Write("Select New Type : ");

            if (!Enum.TryParse<SportTypes>(Console.ReadLine(), out var type) ||
                !Enum.IsDefined(type))
            {
                Console.WriteLine("Invalid Type");
                return;
            }

            Console.Write("Enter New Zone (A, B, C) : ");

            if (!Enum.TryParse<Zones>(Console.ReadLine(), true, out var zone) ||
                !Enum.IsDefined(zone))
            {
                Console.WriteLine("Invalid Zone");
                return;
            }

            sport.Type = type;
            sport.Zone = zone;

            Console.WriteLine("Edit Sport Successfully");
            Console.WriteLine($"New Rate : {sport.Rate:N2}");
        }

        public void Delete()
        {
            Console.Write("\nEnter ID : ");
            var id = (Console.ReadLine() ?? "").Trim().ToUpper();

            var sport = Sports.Find(s => s.Id == id);

            if (sport == null)
            {
                Console.WriteLine("Sport Not Found");
                return;
            }

            if (HasTransactions(id))
            {
                Console.WriteLine("Cannot Delete: Sport Has Transactions");
                return;
            }

            Sports.Remove(sport);

            Console.WriteLine("Delete Sport Successfully");
        }

        private bool HasTransactions(string id)
        {
            return Customers
                .SelectMany(c => c.Transactions)
                .Any(t => t.SportId == id);
        }

        public void GenerateTransactions()
        {
            if (Sports.Count == 0)
            {
                Console.WriteLine("No Sport Data");
                return;
            }

            //var count = Rnd.Next(5, 11);
            var count = Rnd.Next(2, 4);

            Customers.Clear();

            for (int i = 1; i <= count; i++)
            {
                // สร้างข้อมูลลูกค้า
                var customer = new Customer
                {
                    Id = $"C{Customers.Count + 1:000}",
                    MemberType = (MemberTypes)Rnd.Next(2),
                    Day = (Days)Rnd.Next(7)
                };

                // สุ่มสนามกีฬา 1-3 สนาม ไม่ซ้ำกัน
                var sports = Sports
                    .OrderBy(s => Rnd.Next())
                    .Take(Rnd.Next(1, 4))
                    .ToList();

                // สร้างรายการใช้บริการแต่ละสนาม
                foreach (var s in sports)
                {
                    var transaction = new Transaction
                    {
                        SportId = s.Id,
                        Type = s.Type,
                        Rate = s.Rate,
                        Hours = Rnd.Next(1, 6),
                        Customer = customer
                    };

                    customer.Transactions.Add(transaction);
                }

                // เพิ่มข้อมูลลูกค้า
                Customers.Add(customer);
            }

            DisplayTransaction();
        }

        public void DisplayTransaction()
        {
            if (Customers.Count == 0)
            {
                Console.WriteLine("No Customer Data");
                return;
            }

            foreach (var c in Customers)
            {
                Console.WriteLine($"\nCustomer ID : {c.Id}  " +
                                  $"Member Type : {c.MemberType}  " +
                                  $"Day : {c.Day}");

                Console.WriteLine(new string('-', 80));

                Console.WriteLine($"{"ID",-8} {"Rate",10} {"Hours",6} " +
                                  $"{"Amount",12} {"Discount",10} " +
                                  $"{"Extra",10} {"Net",12}");

                Console.WriteLine(new string('-', 80));

                foreach (var t in c.Transactions)
                {
                    Console.WriteLine($"{t.SportId,-8} {t.Rate,10:N2} " +
                                      $"{t.Hours,6} {t.Amount,12:N2} " +
                                      $"{t.Discount,10:N2} {t.Extra,10:N2} " +
                                      $"{t.Net,12:N2}");
                }

                Console.WriteLine(new string('-', 80));

                Console.WriteLine($"{"Total",-8} {"",10} " +
                                  $"{c.TotalHours,6} " +
                                  $"{c.TotalAmount,12:N2} " +
                                  $"{c.TotalDiscount,10:N2} " +
                                  $"{c.TotalExtra,10:N2} " +
                                  $"{c.TotalNet,12:N2}");

                Console.WriteLine(new string('-', 80));
            }
        }

        public void SportReport()
        {
            if (Sports.Count == 0)
            {
                Console.WriteLine("No Sport Data");
                return;
            }

            Console.WriteLine("\nSport Report");
            Console.WriteLine(new string('-', 70));

            Console.WriteLine($"{"Zone",-12} {"Type",-15} " +
                              $"{"Sport ID",-30} {"Count",8}");

            Console.WriteLine(new string('-', 70));

            var zones = Sports
                .GroupBy(s => s.Zone)
                .OrderBy(g => g.Key);

            foreach (var z in zones)
            {
                var types = z
                    .GroupBy(s => s.Type)
                    .OrderBy(g => g.Key);

                var zone = z.Key.ToString();

                foreach (var t in types)
                {
                    var ids = string.Join(", ",
                        t.OrderBy(s => s.Id).Select(s => s.Id));

                    Console.WriteLine($"{zone,-12} {t.Key,-15} " +
                                      $"{ids,-30} {t.Count(),8}");

                    zone = "";
                }

                Console.WriteLine($"{"Subtotal",-12} {"",-15} " +
                                  $"{"",-30} {z.Count(),8}");

                Console.WriteLine(new string('-', 70));
            }

            Console.WriteLine($"{"Total",-12} {"",-15} " +
                              $"{"",-30} {Sports.Count,8}");

            Console.WriteLine(new string('-', 70));

            SportSummary();
        }

        private void SportSummary()
        {
            // โซนที่มีจำนวนสนามมากที่สุด
            var zones = Sports.GroupBy(s => s.Zone);

            var maxZone = zones.Max(g => g.Count());

            var zoneNames = zones
                .Where(g => g.Count() == maxZone)
                .OrderBy(g => g.Key)
                .Select(g => g.Key);

            // ประเภทสนามที่มีจำนวนมากที่สุด
            var types = Sports.GroupBy(s => s.Type);

            var maxType = types.Max(g => g.Count());

            var typeNames = types
                .Where(g => g.Count() == maxType)
                .OrderBy(g => g.Key)
                .Select(g => g.Key);

            // ค่าบริการสูงที่สุด
            var maxRate = Sports.Max(s => s.Rate);

            var maxIds = Sports
                .Where(s => s.Rate == maxRate)
                .OrderBy(s => s.Id)
                .Select(s => s.Id);

            // ค่าบริการต่ำที่สุด
            var minRate = Sports.Min(s => s.Rate);

            var minIds = Sports
                .Where(s => s.Rate == minRate)
                .OrderBy(s => s.Id)
                .Select(s => s.Id);

            // แสดงผล
            Console.WriteLine($"Max Zone : {string.Join(", ", zoneNames)} ({maxZone})");

            Console.WriteLine($"Max Type : {string.Join(", ", typeNames)} ({maxType})");

            Console.WriteLine($"Max Rate : {maxRate:N2} ({string.Join(", ", maxIds)})");

            Console.WriteLine($"Min Rate : {minRate:N2} ({string.Join(", ", minIds)})");
        }

        public void TransactionReport()
        {
            if (!Customers.SelectMany(c => c.Transactions).Any())
            {
                Console.WriteLine("No Transaction Data");
                return;
            }

            ReportByType();
            ReportByDay();
            TransactionSummary();
        }

        private void ReportByType()
        {
            var transactions = Customers
                .SelectMany(c => c.Transactions);

            var groups = transactions
                .GroupBy(t => t.Type)
                .OrderByDescending(g => g.Sum(t => t.Net))
                .ThenBy(g => g.Key.ToString());

            Console.WriteLine("\nReport by Sport Type");
            Console.WriteLine(new string('-', 60));

            Console.WriteLine($"{"Type",-18} {"Count",8} " +
                              $"{"Sum Hours",12} {"Sum Net",15}");

            Console.WriteLine(new string('-', 60));

            foreach (var g in groups)
            {
                Console.WriteLine($"{g.Key,-18} {g.Count(),8} " +
                                  $"{g.Sum(t => t.Hours),12} " +
                                  $"{g.Sum(t => t.Net),15:N2}");
            }

            Console.WriteLine(new string('-', 60));

            Console.WriteLine($"{"Total",-18} {transactions.Count(),8} " +
                              $"{transactions.Sum(t => t.Hours),12} " +
                              $"{transactions.Sum(t => t.Net),15:N2}");
        }

        private void ReportByDay()
        {
            var transactions = Customers
                .SelectMany(c => c.Transactions);

            Console.WriteLine("\nReport by Day");
            Console.WriteLine(new string('-', 75));

            Console.WriteLine($"{"Day",-10} {"Member",10} " +
                              $"{"General",10} {"Count All",10} " +
                              $"{"Hours",10} {"Sum Net",15}");

            Console.WriteLine(new string('-', 75));

            foreach (var day in Enum.GetValues<Days>())
            {
                var items = transactions
                    .Where(t => t.Customer.Day == day);

                var member = items.Count(t =>
                    t.Customer.MemberType == MemberTypes.Member);

                var general = items.Count(t =>
                    t.Customer.MemberType == MemberTypes.General);

                Console.WriteLine($"{day,-10} {member,10} " +
                                  $"{general,10} {items.Count(),10} " +
                                  $"{items.Sum(t => t.Hours),10} " +
                                  $"{items.Sum(t => t.Net),15:N2}");
            }

            Console.WriteLine(new string('-', 75));

            var totalMember = transactions.Count(t =>
                t.Customer.MemberType == MemberTypes.Member);

            var totalGeneral = transactions.Count(t =>
                t.Customer.MemberType == MemberTypes.General);

            Console.WriteLine($"{"Total",-10} {totalMember,10} " +
                              $"{totalGeneral,10} {transactions.Count(),10} " +
                              $"{transactions.Sum(t => t.Hours),10} " +
                              $"{transactions.Sum(t => t.Net),15:N2}");
        }

        private void TransactionSummary()
        {
            var transactions = Customers
                .SelectMany(c => c.Transactions);

            // 1. สนามที่มีชั่วโมงใช้บริการสูงที่สุด 3 อันดับ
            var topSports = transactions
                .GroupBy(t => t.SportId)
                .OrderByDescending(g => g.Sum(t => t.Hours))
                .ThenBy(g => g.Key)
                .Take(3);

            Console.WriteLine("\nTop 3 Sports by Hours");
            Console.WriteLine(new string('-', 30));

            Console.WriteLine($"{"Sport ID",-15} {"Hours",10}");

            foreach (var g in topSports)
            {
                Console.WriteLine($"{g.Key,-15} {g.Sum(t => t.Hours),10}");
            }

            Console.WriteLine(new string('-', 30));

            // 2. วันที่มีค่าบริการสุทธิรวมสูงที่สุด
            var days = transactions
                .GroupBy(t => t.Customer.Day);

            var maxDayNet = days.Max(g => g.Sum(t => t.Net));

            var bestDays = days
                .Where(g => g.Sum(t => t.Net) == maxDayNet)
                .OrderBy(g => g.Key)
                .Select(g => g.Key);

            Console.WriteLine($"Best Day : " +
                              $"{string.Join(", ", bestDays)} " +
                              $"({maxDayNet:N2})");

            // 3. ลูกค้าที่มีค่าบริการสุทธิรวมสูงที่สุด
            var maxCustomerNet = Customers.Max(c => c.TotalNet);

            var topCustomers = Customers
                .Where(c => c.TotalNet == maxCustomerNet)
                .OrderBy(c => c.Id)
                .Select(c => c.Id);

            Console.WriteLine($"Top Customer : " +
                              $"{string.Join(", ", topCustomers)} " +
                              $"({maxCustomerNet:N2})");

            // 4. ค่าบริการสุทธิเฉลี่ยต่อรายการ
            var averageNet = transactions.Average(t => t.Net);

            Console.WriteLine($"Average Net : {averageNet:N2}");
        }
    }


}
