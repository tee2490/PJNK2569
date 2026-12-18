using PJNK2569_04.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_04.Services
{
    public class BakeryService : IBakeryService
    {
        public List<Product> Products = new List<Product>();
        List<Customer> Customers = new List<Customer>();
        public Random Rnd = new Random();

        public void Mock()
        {
            Products.Clear();
            Customers.Clear();

            int n = Rnd.Next(5, 11);
            double[] prices = { 20, 30, 40, 50 };

            for (int i = 1; i <= n; i++)
            {
                Products.Add(new Product
                {
                    Id = $"P{i:D2}",
                    Type = (BakeryType)Rnd.Next(3),
                    Price = prices[Rnd.Next(prices.Length)]
                });
            }
        }

        public void Display()
        {
            Console.WriteLine($"{"ID",-8} {"Type",-12} {"Price",10}");

            foreach (var p in Products)
            {
                Console.WriteLine($"{p.Id,-8} {p.Type,-12} {p.Price,10:N2}");
            }
        }

        public void Report()
        {
            if (Products.Count == 0)
            {
                Console.WriteLine("No product data.");
                return;
            }

            var max = Products.Max(p => p.Price);
            var min = Products.Min(p => p.Price);
            var avg = Products.Average(p => p.Price);

            var maxIds = Products
                .Where(p => p.Price == max)
                .Select(p => p.Id);

            var minIds = Products
                .Where(p => p.Price == min)
                .Select(p => p.Id);

            Console.WriteLine($"Max Price : {max:N2} ({string.Join(", ", maxIds)})");
            Console.WriteLine($"Min Price : {min:N2} ({string.Join(", ", minIds)})");
            Console.WriteLine($"Average Price : {avg:N2}");

            Console.WriteLine();
            Console.WriteLine($"{"Type",-12} {"Count",8}");

            foreach (var type in Enum.GetValues<BakeryType>())
            {
                var count = Products.Count(p => p.Type == type);

                Console.WriteLine($"{type,-12} {count,8}");
            }

            Console.WriteLine(new string('-', 21));
            Console.WriteLine($"{"Total",-12} {Products.Count,8}");
        }

        public void CreateOrders()
        {
            if (Products.Count == 0)
            {
                Console.WriteLine("No product data.");
                return;
            }

            int n = Rnd.Next(3, 6);

            for (int i = 0; i < n; i++)
            {
                // สร้างลูกค้า
                var customer = new Customer
                {
                    Id = $"C{Customers.Count + 1:D2}",
                    Type = (MemberType)Rnd.Next(2)
                };

                // สุ่มขนม 2-3 รายการ ไม่ซ้ำกัน
                var products = Products
                    .OrderBy(p => Rnd.Next())
                    .Take(Rnd.Next(2, 4))
                    .ToList();

                // สร้างรายการสั่งซื้อ
                foreach (var p in products)
                {
                    var item = new OrderItem
                    {
                        Customer = customer,
                        Product = p,
                        Qty = Rnd.Next(1, 6)
                    };

                    customer.Items.Add(item);
                }

                Customers.Add(customer);

                DisplayOrder(customer);
            }
        }

        private void DisplayOrder(Customer c)
        {
            Console.WriteLine($"\nCustomer ID : {c.Id} Member Type : {c.Type}");

            Console.WriteLine($"{"ID",-8} {"Price",10} {"Qty",5} " +
                              $"{"Amount",10} {"Discount",10} {"Net",10}");

            foreach (var p in c.Items)
            {
                Console.WriteLine($"{p.Product.Id,-8} " +
                                  $"{p.Product.Price,10:N2} " +
                                  $"{p.Qty,5} " +
                                  $"{p.Amount,10:N2} " +
                                  $"{p.Discount,10:N2} " +
                                  $"{p.Net,10:N2}");
            }

            Console.WriteLine(new string('-', 58));

            Console.WriteLine($"{"Total",-8} {"",10} " +
                              $"{c.TotalQty,5} " +
                              $"{c.TotalAmount,10:N2} " +
                              $"{c.TotalDiscount,10:N2} " +
                              $"{c.TotalNet,10:N2}");
        }

        public void SalesReport()
        {
            if (Customers.Count == 0)
            {
                Console.WriteLine("No sales data.");
                return;
            }

            // รวมรายการสั่งซื้อของลูกค้าทุกคน
            var items = Customers.SelectMany(c => c.Items).ToList();

            // 4.1 รายงานยอดขายจำแนกตามประเภทขนม
            var groups = Enum.GetValues<BakeryType>()
                .Select(type => new
                {
                    Type = type,
                    Qty = items.Where(p => p.Product.Type == type)
                               .Sum(p => p.Qty),
                    Net = items.Where(p => p.Product.Type == type)
                               .Sum(p => p.Net)
                })
                .OrderByDescending(g => g.Net);

            Console.WriteLine("\nSales Summary by Bakery Type");

            Console.WriteLine($"{"Type",-12} {"Sum Qty",10} {"Sum Net",12}");

            foreach (var g in groups)
            {
                Console.WriteLine($"{g.Type,-12} {g.Qty,10} {g.Net,12:N2}");
            }

            Console.WriteLine(new string('-', 36));

            Console.WriteLine($"{"Total",-12} " +
                              $"{items.Sum(p => p.Qty),10} " +
                              $"{items.Sum(p => p.Net),12:N2}");

            // 4.2.1 ขนมที่ขายได้จำนวนชิ้นมากที่สุด
            var productGroups = items
                .GroupBy(p => p.Product.Id)
                .Select(g => new
                {
                    Id = g.Key,
                    Qty = g.Sum(p => p.Qty)
                })
                .ToList();

            var maxQty = productGroups.Max(g => g.Qty);

            var bestProducts = productGroups
                .Where(g => g.Qty == maxQty)
                .Select(g => g.Id);

            // 4.2.2 ลูกค้าที่มียอดซื้อสุทธิสูงที่สุด
            var maxNet = Customers.Max(c => c.TotalNet);

            var topCustomers = Customers
                .Where(c => c.TotalNet == maxNet)
                .Select(c => c.Id);

            // 4.2.3 ยอดขายสุทธิเฉลี่ยต่อลูกค้า
            var avgNet = Customers.Average(c => c.TotalNet);

            Console.WriteLine();

            Console.WriteLine($"Best Selling Product : " +
                              $"{string.Join(", ", bestProducts)} ({maxQty} Pieces)");

            Console.WriteLine($"Top Customer : " +
                              $"{string.Join(", ", topCustomers)} ({maxNet:N2})");

            Console.WriteLine($"Average Net per Customer : {avgNet:N2}");
        }

    }
}
