using PJNK2569_01.Models;

namespace PJNK2569_01.Services
{
    public class BeverageService : IBeverageService
    {
        public List<Beverage> Beverages { get; set; } = new();

        public List<Customer> Customers { get; set; } = new();


        private static readonly Random Rnd = new();

        public void Generate()
        {
            Beverages.Clear();
            Customers.Clear();

            var count = Rnd.Next(10, 16);

            for (int i = 1; i <= count; i++)
            {
                var beverage = new Beverage
                {
                    Id = $"B{i:00}",
                    Type = (BeverageTypes)Rnd.Next(4),
                    Price = Rnd.Next(3, 8) * 10
                };

                Beverages.Add(beverage);
            }
        }

        public void Display()
        {
            if (Beverages.Count == 0)
            {
                Console.WriteLine("No Beverage Data");
                return;
            }

            Console.WriteLine("\nBeverage Data");
            Console.WriteLine(new string('-', 55));

            Console.WriteLine($"{"ID",-8} {"Name",-18} " +
                              $"{"Type",-15} {"Price",10}");

            Console.WriteLine(new string('-', 55));

            foreach (var b in Beverages)
            {
                Console.WriteLine($"{b.Id,-8} {b.Name,-18} " +
                                  $"{b.Type,-15} {b.Price,10:N2}");
            }

            Console.WriteLine(new string('-', 55));

            Console.WriteLine($"Total : {Beverages.Count}");
        }

        public void BeverageReport()
        {
            if (Beverages.Count == 0)
            {
                Console.WriteLine("No Beverage Data");
                return;
            }

            // ราคาสูงที่สุด
            var maxPrice = Beverages.Max(b => b.Price);

            var maxIds = Beverages
                .Where(b => b.Price == maxPrice)
                .Select(b => b.Id);

            // ราคาต่ำที่สุด
            var minPrice = Beverages.Min(b => b.Price);

            var minIds = Beverages
                .Where(b => b.Price == minPrice)
                .Select(b => b.Id);

            // ราคาเฉลี่ย
            var avgPrice = Beverages.Average(b => b.Price);

            Console.WriteLine("\nBeverage Report");

            Console.WriteLine($"Max Price : {maxPrice:N2} " +
                              $"({string.Join(", ", maxIds)})");

            Console.WriteLine($"Min Price : {minPrice:N2} " +
                              $"({string.Join(", ", minIds)})");

            Console.WriteLine($"Average Price : {avgPrice:N2}");

            // รายงานจำแนกตามประเภท
            Console.WriteLine(new string('-', 45));

            Console.WriteLine($"{"Type",-15} {"Count",8} " +
                              $"{"Average Price",18}");

            Console.WriteLine(new string('-', 45));

            foreach (var type in Enum.GetValues<BeverageTypes>())
            {
                var items = Beverages
                    .Where(b => b.Type == type)
                    .ToList();

                var count = items.Count;

                var avg = count > 0
                    ? items.Average(b => b.Price) : 0;

                Console.WriteLine($"{type,-15} {count,8} {avg,18:N2}");
            }

            Console.WriteLine(new string('-', 45));

            Console.WriteLine($"{"Total",-15} {Beverages.Count,8} " +
                              $"{avgPrice,18:N2}");

            Console.WriteLine(new string('-', 45));
        }

        public void GenerateOrders()
        {
            if (Beverages.Count == 0)
            {
                Console.WriteLine("No Beverage Data");
                return;
            }

            var count = Rnd.Next(5, 11);

            for (int i = 1; i <= count; i++)
            {
                // สร้างข้อมูลลูกค้า
                var customer = new Customer
                {
                    Id = $"C{Customers.Count + 1:00}",
                    MemberType = (MemberTypes)Rnd.Next(2),
                    Period = (Periods)Rnd.Next(3)
                };

                // สุ่มเครื่องดื่ม 2-4 รายการ ไม่ซ้ำกัน
                var beverages = Beverages
                    .OrderBy(b => Rnd.Next())
                    .Take(Rnd.Next(2, 5))
                    .ToList();

                // สร้างรายการสั่งซื้อ
                foreach (var b in beverages)
                {
                    var order = new Order
                    {
                        Beverage = b,
                        Customer = customer,
                        Qty = Rnd.Next(1, 4)
                    };

                    customer.Orders.Add(order);
                }

                Customers.Add(customer);
            }

            DisplayOrders();
        }

        public void DisplayOrders()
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
                                  $"Period : {c.Period}");

                Console.WriteLine(new string('-', 85));

                Console.WriteLine($"{"ID",-8} {"Name",-15} " +
                                  $"{"Price",8} {"Qty",5} " +
                                  $"{"Amount",10} {"Discount",10} " +
                                  $"{"Net",10}");

                Console.WriteLine(new string('-', 85));

                foreach (var o in c.Orders)
                {
                    Console.WriteLine($"{o.Beverage.Id,-8} " +
                                      $"{o.Beverage.Name,-15} " +
                                      $"{o.Beverage.Price,8:N2} " +
                                      $"{o.Qty,5} " +
                                      $"{o.Amount,10:N2} " +
                                      $"{o.Discount,10:N2} " +
                                      $"{o.Net,10:N2}");
                }

                Console.WriteLine(new string('-', 85));

                Console.WriteLine($"{"Total",-8} {"",-15} {"",8} " +
                                  $"{c.TotalQty,5} " +
                                  $"{c.TotalAmount,10:N2} " +
                                  $"{c.TotalDiscount,10:N2} " +
                                  $"{c.TotalNet,10:N2}");

                Console.WriteLine(new string('-', 85));
            }
        }

        public void SalesReport()
        {
            if (!Customers.SelectMany(c => c.Orders).Any())
            {
                Console.WriteLine("No Order Data");
                return;
            }

            ReportByType();
            ReportByPeriod();
            SalesSummary();
        }

        private void ReportByType()
        {
            var orders = Customers.SelectMany(c => c.Orders);

            var items = Enum.GetValues<BeverageTypes>()
                .Select(type => new
                {
                    Type = type,
                    Qty = orders
                        .Where(o => o.Beverage.Type == type)
                        .Sum(o => o.Qty),
                    Net = orders
                        .Where(o => o.Beverage.Type == type)
                        .Sum(o => o.Net)
                })
                .OrderByDescending(x => x.Net);

            Console.WriteLine("\nSales Report by Beverage Type");
            Console.WriteLine(new string('-', 50));

            Console.WriteLine($"{"Type",-15} {"Sum Quantity",15} " +
                              $"{"Sum Net",15}");

            Console.WriteLine(new string('-', 50));

            foreach (var x in items)
            {
                Console.WriteLine($"{x.Type,-15} {x.Qty,15} " +
                                  $"{x.Net,15:N2}");
            }

            Console.WriteLine(new string('-', 50));

            Console.WriteLine($"{"Total",-15} " +
                              $"{orders.Sum(o => o.Qty),15} " +
                              $"{orders.Sum(o => o.Net),15:N2}");
        }

        private void ReportByPeriod()
        {
            Console.WriteLine("\nSales Report by Period");
            Console.WriteLine(new string('-', 65));

            Console.WriteLine($"{"Period",-15} {"Customers",12} " +
                              $"{"Sum Quantity",15} {"Sum Net",15}");

            Console.WriteLine(new string('-', 65));

            foreach (var period in Enum.GetValues<Periods>())
            {
                var items = Customers
                    .Where(c => c.Period == period);

                var count = items.Count();
                var qty = items.Sum(c => c.TotalQty);
                var net = items.Sum(c => c.TotalNet);

                Console.WriteLine($"{period,-15} {count,12} " +
                                  $"{qty,15} {net,15:N2}");
            }

            Console.WriteLine(new string('-', 65));

            Console.WriteLine($"{"Total",-15} {Customers.Count,12} " +
                              $"{Customers.Sum(c => c.TotalQty),15} " +
                              $"{Customers.Sum(c => c.TotalNet),15:N2}");
        }

        private void SalesSummary()
        {
            var orders = Customers.SelectMany(c => c.Orders);

            // 1. เครื่องดื่มที่ขายได้จำนวนแก้วมากที่สุด
            var groups = orders.GroupBy(o => o.Beverage);

            var maxQty = groups.Max(g => g.Sum(o => o.Qty));

            var topBeverages = groups
                .Where(g => g.Sum(o => o.Qty) == maxQty)
                .OrderBy(g => g.Key.Id);

            Console.WriteLine("\nBest Selling Beverages");
            Console.WriteLine(new string('-', 45));

            Console.WriteLine($"{"ID",-10} {"Name",-20} {"Qty",8}");

            foreach (var g in topBeverages)
            {
                Console.WriteLine($"{g.Key.Id,-10} " +
                                  $"{g.Key.Name,-20} {maxQty,8}");
            }

            Console.WriteLine(new string('-', 45));

            // 2. ลูกค้าที่มียอดซื้อสุทธิสูงที่สุด
            var maxNet = Customers.Max(c => c.TotalNet);

            var topCustomers = Customers
                .Where(c => c.TotalNet == maxNet)
                .Select(c => c.Id);

            Console.WriteLine($"Top Customer : " +
                              $"{string.Join(", ", topCustomers)} " +
                              $"({maxNet:N2})");

            // 3. ช่วงเวลาที่มียอดขายสุทธิสูงที่สุด
            var periods = Customers.GroupBy(c => c.Period);

            var maxPeriodNet = periods
                .Max(g => g.Sum(c => c.TotalNet));

            var bestPeriods = periods
                .Where(g => g.Sum(c => c.TotalNet) == maxPeriodNet)
                .Select(g => g.Key);

            Console.WriteLine($"Best Period : " +
                              $"{string.Join(", ", bestPeriods)} " +
                              $"({maxPeriodNet:N2})");

            // 4. ยอดขายสุทธิเฉลี่ยต่อลูกค้า
            var avgNet = Customers.Average(c => c.TotalNet);

            Console.WriteLine($"Average Net per Customer : {avgNet:N2}");
        }
    }


}





