using PJNK2569_05.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_05.Services
{
    public class BicycleService : IBicycleService
    {
        List<Bicycle> Bicycles = new List<Bicycle>();
        List<Customer> Customers = new List<Customer>();
        Random Rnd = new Random();

        public void Mock()
        {
            Bicycles.Clear();

            int n = Rnd.Next(8, 13);

            for (int i = 1; i <= n; i++)
            {
                Bicycles.Add(new Bicycle
                {
                    Id = $"B{i:D2}",
                    Type = (BicycleType)Rnd.Next(3),
                    Grade = (BicycleGrade)Rnd.Next(2)
                });
            }
        }

        public void Display()
        {
            Console.WriteLine($"{"ID",-8} {"Type",-12} " +
                              $"{"Grade",-10} {"Rate",10}");

            foreach (var b in Bicycles)
            {
                Console.WriteLine($"{b.Id,-8} {b.Type,-12} " +
                                  $"{b.Grade,-10} {b.Rate,10:N2}");
            }
        }

        public void Report()
        {
            if (Bicycles.Count == 0)
            {
                Console.WriteLine("No bicycle data.");
                return;
            }

            // ค่าเช่าสูงสุด ต่ำสุด และค่าเฉลี่ย
            var max = Bicycles.Max(b => b.Rate);
            var min = Bicycles.Min(b => b.Rate);
            var avg = Bicycles.Average(b => b.Rate);

            var maxIds = Bicycles
                .Where(b => b.Rate == max)
                .Select(b => b.Id);

            var minIds = Bicycles
                .Where(b => b.Rate == min)
                .Select(b => b.Id);

            Console.WriteLine($"Max Rate : {max:N2} ({string.Join(", ", maxIds)})");
            Console.WriteLine($"Min Rate : {min:N2} ({string.Join(", ", minIds)})");
            Console.WriteLine($"Average Rate : {avg:N2}");

            // สรุปข้อมูลจำแนกตามประเภทและระดับ
            Console.WriteLine();
            Console.WriteLine($"{"Type",-12} {"Normal",8} {"Premium",8} " +
                              $"{"Total",8} {"Avg Rate",10}");

            foreach (var type in Enum.GetValues<BicycleType>())
            {
                var group = Bicycles
                    .Where(b => b.Type == type)
                    .ToList();

                var normal = group.Count(b => b.Grade == BicycleGrade.Normal);
                var premium = group.Count(b => b.Grade == BicycleGrade.Premium);
                var total = group.Count;
                var avgRate = total > 0 ? group.Average(b => b.Rate) : 0;

                Console.WriteLine($"{type,-12} {normal,8} {premium,8} " +
                                  $"{total,8} {avgRate,10:N2}");
            }

            // สรุปยอดรวม
            var totalNormal = Bicycles.Count(b => b.Grade == BicycleGrade.Normal);
            var totalPremium = Bicycles.Count(b => b.Grade == BicycleGrade.Premium);

            Console.WriteLine(new string('-', 50));

            Console.WriteLine($"{"Total",-12} {totalNormal,8} {totalPremium,8} " +
                              $"{Bicycles.Count,8} {avg,10:N2}");
        }

        public void CreateRentals()
        {
            if (Bicycles.Count == 0)
            {
                Console.WriteLine("No bicycle data.");
                return;
            }

            int n = Rnd.Next(3, 6);

            for (int i = 0; i < n; i++)
            {
                var customer = new Customer
                {
                    Id = $"C{Customers.Count + 1:D2}",
                    Type = (MemberType)Rnd.Next(2),
                    Period = (Period)Rnd.Next(3)
                };

                // สุ่มจักรยาน 1-3 คัน ไม่ซ้ำกัน
                var bicycles = Bicycles
                    .OrderBy(b => Rnd.Next())
                    .Take(Rnd.Next(1, 4))
                    .ToList();

                foreach (var b in bicycles)
                {
                    var item = new RentalItem
                    {
                        Customer = customer,
                        Bicycle = b,
                        Hours = Rnd.Next(1, 6)
                    };

                    customer.Items.Add(item);
                }

                Customers.Add(customer);

                DisplayRental(customer);
            }
        }

        private void DisplayRental(Customer c)
        {
            Console.WriteLine($"\nCustomer ID : {c.Id} | {c.Type} | {c.Period}");

            Console.WriteLine($"{"ID",-8} {"Rate",10} {"Hours",6} " +
                              $"{"Amount",10} {"Discount",10} " +
                              $"{"Extra",10} {"Net",10}");

            foreach (var p in c.Items)
            {
                Console.WriteLine($"{p.Bicycle.Id,-8} " +
                                  $"{p.Bicycle.Rate,10:N2} " +
                                  $"{p.Hours,6} " +
                                  $"{p.Amount,10:N2} " +
                                  $"{p.Discount,10:N2} " +
                                  $"{p.Extra,10:N2} " +
                                  $"{p.Net,10:N2}");
            }

            Console.WriteLine(new string('-', 70));

            Console.WriteLine($"{"Total",-8} {"",10} " +
                              $"{c.TotalHours,6} " +
                              $"{c.TotalAmount,10:N2} " +
                              $"{c.TotalDiscount,10:N2} " +
                              $"{c.TotalExtra,10:N2} " +
                              $"{c.TotalNet,10:N2}");
        }

        public void RentalReport()
        {
            var items = Customers.SelectMany(c => c.Items).ToList();

            if (items.Count == 0)
            {
                Console.WriteLine("No rental data.");
                return;
            }

            ReportByType(items);
            ReportByPeriod();
            ReportSummary(items);
        }

        private void ReportByType(List<RentalItem> items)
        {
            var groups = Enum.GetValues<BicycleType>()
                .Select(type => new
                {
                    Type = type,
                    Count = items.Count(p => p.Bicycle.Type == type),
                    Hours = items.Where(p => p.Bicycle.Type == type)
                                 .Sum(p => p.Hours),
                    Net = items.Where(p => p.Bicycle.Type == type)
                               .Sum(p => p.Net)
                })
                .OrderByDescending(g => g.Net);

            Console.WriteLine("\nRental Summary by Bicycle Type");

            Console.WriteLine($"{"Type",-12} {"Count",8} " +
                              $"{"Sum Hours",12} {"Sum Net",12}");

            foreach (var g in groups)
            {
                Console.WriteLine($"{g.Type,-12} {g.Count,8} " +
                                  $"{g.Hours,12} {g.Net,12:N2}");
            }

            Console.WriteLine(new string('-', 47));

            Console.WriteLine($"{"Total",-12} {items.Count,8} " +
                              $"{items.Sum(p => p.Hours),12} " +
                              $"{items.Sum(p => p.Net),12:N2}");
        }

        private void ReportByPeriod()
        {
            Console.WriteLine("\nRental Summary by Period");

            Console.WriteLine($"{"Period",-12} {"Member",8} " +
                              $"{"General",8} {"Hours",8} {"Sum Net",12}");

            foreach (var period in Enum.GetValues<Period>())
            {
                var group = Customers
                    .Where(c => c.Period == period)
                    .ToList();

                var member = group.Count(c => c.Type == MemberType.Member);
                var general = group.Count(c => c.Type == MemberType.General);
                var hours = group.Sum(c => c.TotalHours);
                var net = group.Sum(c => c.TotalNet);

                Console.WriteLine($"{period,-12} {member,8} " +
                                  $"{general,8} {hours,8} {net,12:N2}");
            }

            var totalMember = Customers.Count(c => c.Type == MemberType.Member);
            var totalGeneral = Customers.Count(c => c.Type == MemberType.General);

            Console.WriteLine(new string('-', 52));

            Console.WriteLine($"{"Total",-12} {totalMember,8} " +
                              $"{totalGeneral,8} " +
                              $"{Customers.Sum(c => c.TotalHours),8} " +
                              $"{Customers.Sum(c => c.TotalNet),12:N2}");
        }

        private void ReportSummary(List<RentalItem> items)
        {
            // 1. จักรยานที่มีชั่วโมงเช่ารวมสูงที่สุด
            var bicycleGroups = items
                .GroupBy(p => p.Bicycle.Id)
                .Select(g => new
                {
                    Id = g.Key,
                    Hours = g.Sum(p => p.Hours)
                })
                .ToList();

            var maxHours = bicycleGroups.Max(g => g.Hours);

            var bestBicycles = bicycleGroups
                .Where(g => g.Hours == maxHours)
                .Select(g => g.Id);

            // 2. ลูกค้าที่มีค่าบริการสุทธิสูงที่สุด
            var maxNet = Customers.Max(c => c.TotalNet);

            var topCustomers = Customers
                .Where(c => c.TotalNet == maxNet)
                .Select(c => c.Id);

            // 3. ช่วงเวลาที่มีรายได้สุทธิสูงที่สุด
            var periodGroups = Customers
                .GroupBy(c => c.Period)
                .Select(g => new
                {
                    Period = g.Key,
                    Net = g.Sum(c => c.TotalNet)
                })
                .ToList();

            var maxPeriodNet = periodGroups.Max(g => g.Net);

            var bestPeriods = periodGroups
                .Where(g => g.Net == maxPeriodNet)
                .Select(g => g.Period);

            // 4. รายได้สุทธิเฉลี่ยต่อลูกค้า
            var avgNet = Customers.Average(c => c.TotalNet);

            Console.WriteLine();

            Console.WriteLine($"Most Rented Bicycle : " +
                              $"{string.Join(", ", bestBicycles)} ({maxHours} Hours)");

            Console.WriteLine($"Top Customer : " +
                              $"{string.Join(", ", topCustomers)} ({maxNet:N2})");

            Console.WriteLine($"Best Period : " +
                              $"{string.Join(", ", bestPeriods)} ({maxPeriodNet:N2})");

            Console.WriteLine($"Average Net per Customer : {avgNet:N2}");
        }
    }
}
