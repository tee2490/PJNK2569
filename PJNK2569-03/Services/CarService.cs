using PJNK2569_03.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_03.Services
{
    public class CarService : ICarService
    {
        List<Car> Cars = new List<Car>();
        List<Customer> Customers = new List<Customer>();
        Random Rnd = new Random();

        public void Mock()
        {
            Cars.Clear();
            Customers.Clear();

            int n = Rnd.Next(15, 26);

            for (int i = 1; i <= n; i++)
            {
                Cars.Add(new Car
                {
                    Id = $"C{i:D3}",
                    Type = (CarType)Rnd.Next(4),
                    Province = (Province)Rnd.Next(4),
                    Year = Rnd.Next(2020, 2027)
                });
            }
        }

        public void Display()
        {
            if (Cars.Count == 0)
            {
                Console.WriteLine("No car data.");
                return;
            }

            Console.WriteLine($"{"ID",-6} {"Name",-12} {"Type",-10} " +
                              $"{"Province",-15} {"Year",6} " +
                              $"{"Rate",12} {"Status",-10}");

            foreach (var c in Cars.OrderBy(c => c.Id))
            {
                Console.WriteLine($"{c.Id,-6} {c.Name,-12} {c.Type,-10} " +
                                  $"{c.Province,-15} {c.Year,6} " +
                                  $"{c.Rate,12:N2} {c.Status,-10}");
            }
        }

        public void Create()
        {
            Console.Write("Car ID : ");
            string id = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (!System.Text.RegularExpressions.Regex.IsMatch(id, @"^C[0-9]{3}$"))
            {
                Console.WriteLine("Invalid Car ID.");
                return;
            }

            if (Cars.Any(c => c.Id == id))
            {
                Console.WriteLine("Duplicate Car ID.");
                return;
            }

            if (!InputCarData(out var type, out var province, out var year))
                return;

            Cars.Add(new Car
            {
                Id = id,
                Type = type,
                Province = province,
                Year = year
            });

            Console.WriteLine("Car added successfully.");
        }

        public void Edit()
        {
            Console.Write("Car ID : ");
            string id = (Console.ReadLine() ?? "").Trim().ToUpper();

            var car = Cars.Find(c => c.Id == id);

            if (car == null)
            {
                Console.WriteLine("Car not found.");
                return;
            }

            if (car.Status != CarStatus.Available)
            {
                Console.WriteLine("Car is currently rented.");
                return;
            }

            if (!InputCarData(out var type, out var province, out var year))
                return;

            car.Type = type;
            car.Province = province;
            car.Year = year;

            Console.WriteLine("Car updated successfully.");
        }

        public void Delete()
        {
            Console.Write("Car ID : ");
            string id = (Console.ReadLine() ?? "").Trim().ToUpper();

            var car = Cars.Find(c => c.Id == id);

            if (car == null)
            {
                Console.WriteLine("Car not found.");
                return;
            }

            bool hasHistory = Customers
                .SelectMany(c => c.Items)
                .Any(p => p.Car.Id == id);

            if (hasHistory)
            {
                Console.WriteLine("Cannot delete. Car has rental history.");
                return;
            }

            Cars.Remove(car);

            Console.WriteLine("Car deleted successfully.");
        }

        private bool InputCarData(
            out CarType type,
            out Province province,
            out int year)
        {
            type = default;
            province = default;
            year = 0;

            Console.Write("Type (0.Economy 1.Sedan 2.SUV 3.Van) : ");

            if (!Enum.TryParse(Console.ReadLine(), true, out type) ||
                !Enum.IsDefined(type))
            {
                Console.WriteLine("Invalid Car Type.");
                return false;
            }

            Console.Write("Province (0.Kanchanaburi 1.Ratchaburi " +
                          "2.Nakhonpathom 3.Phetchaburi) : ");

            if (!Enum.TryParse(Console.ReadLine(), true, out province) ||
                !Enum.IsDefined(province))
            {
                Console.WriteLine("Invalid Province.");
                return false;
            }

            Console.Write("Year (2020-2026) : ");

            if (!int.TryParse(Console.ReadLine(), out year) ||
                year < 2020 || year > 2026)
            {
                Console.WriteLine("Invalid Year.");
                return false;
            }

            return true;
        }

        public void Rent()
        {
            int n = Rnd.Next(5, 11);

            for (int i = 0; i < n; i++)
            {
                var cars = Cars
                    .Where(c => c.Status == CarStatus.Available)
                    .OrderBy(c => Rnd.Next())
                    .Take(Rnd.Next(1, 3))
                    .ToList();

                if (cars.Count == 0)
                {
                    Console.WriteLine("No available cars.");
                    break;
                }

                var customer = new Customer
                {
                    Id = $"U{Customers.Count + 1:D3}",
                    Type = (MemberType)Rnd.Next(2),
                    Month = Rnd.Next(1, 13)
                };

                foreach (var car in cars)
                {
                    customer.Items.Add(new RentalItem
                    {
                        Customer = customer,
                        Car = car,
                        Type = car.Type,
                        Province = car.Province,
                        Rate = car.Rate,
                        Days = Rnd.Next(1, 11)
                    });

                    car.Status = CarStatus.Rented;
                }

                Customers.Add(customer);

                DisplayRental(customer);
            }
        }

        private void DisplayRental(Customer c)
        {
            Console.WriteLine($"\nCustomer ID : {c.Id} | " +
                              $"Member Type : {c.Type} | Month : {c.Month}");

            Console.WriteLine($"{"Car ID",-8} {"Rate",10} {"Days",6} " +
                              $"{"Amount",12} {"Discount",10} " +
                              $"{"VAT",10} {"Net",12}");

            foreach (var p in c.Items)
            {
                Console.WriteLine($"{p.Car.Id,-8} {p.Rate,10:N2} " +
                                  $"{p.Days,6} {p.Amount,12:N2} " +
                                  $"{p.Discount,10:N2} {p.VAT,10:N2} " +
                                  $"{p.Net,12:N2}");
            }

            Console.WriteLine(new string('-', 74));

            Console.WriteLine($"{"Total",-8} {"",10} " +
                              $"{c.TotalDays,6} {c.TotalAmount,12:N2} " +
                              $"{c.TotalDiscount,10:N2} {c.TotalVAT,10:N2} " +
                              $"{c.TotalNet,12:N2}");
        }

        public void Return()
        {
            Console.Write("Car ID : ");
            string id = (Console.ReadLine() ?? "").Trim().ToUpper();

            var car = Cars.Find(c => c.Id == id);

            if (car == null)
            {
                Console.WriteLine("Car not found.");
                return;
            }

            if (car.Status != CarStatus.Rented)
            {
                Console.WriteLine("Car is not rented.");
                return;
            }

            var item = Customers
                .SelectMany(c => c.Items)
                .FirstOrDefault(p => p.Car.Id == id && !p.IsReturned);

            if (item == null)
            {
                Console.WriteLine("Rental item not found.");
                return;
            }

            item.LateDays = Rnd.Next(0, 4);
            item.IsReturned = true;

            car.Status = CarStatus.Available;

            Console.WriteLine($"{"Car ID",-8} {"Rate",12} " +
                              $"{"Late Days",10} {"Fine",12} {"Status",-10}");

            Console.WriteLine($"{car.Id,-8} {item.Rate,12:N2} " +
                              $"{item.LateDays,10} {item.Fine,12:N2} " +
                              $"{car.Status,-10}");
        }

        public void CarReport()
        {
            if (Cars.Count == 0)
            {
                Console.WriteLine("No car data.");
                return;
            }

            Console.WriteLine("\n===== CAR INVENTORY REPORT =====");

            ReportByProvince();
            CarSummary();
        }

        private void ReportByProvince()
        {
            Console.WriteLine($"{"Province",-16} {"Type",-10} " +
                              $"{"Total",8} {"Available",10} {"Rented",8}");

            var provinces = Cars
                .GroupBy(c => c.Province)
                .OrderBy(g => g.Key);

            foreach (var province in provinces)
            {
                var types = province
                    .GroupBy(c => c.Type)
                    .OrderBy(g => g.Key);

                foreach (var type in types)
                {
                    int total = type.Count();
                    int available = type.Count(c => c.Status == CarStatus.Available);
                    int rented = type.Count(c => c.Status == CarStatus.Rented);

                    Console.WriteLine($"{province.Key,-16} {type.Key,-10} " +
                                      $"{total,8} {available,10} {rented,8}");
                }

                Console.WriteLine(new string('-', 56));

                Console.WriteLine($"{"Subtotal",-16} {"",10} " +
                                  $"{province.Count(),8} " +
                                  $"{province.Count(c => c.Status == CarStatus.Available),10} " +
                                  $"{province.Count(c => c.Status == CarStatus.Rented),8}");

                Console.WriteLine();
            }

            Console.WriteLine(new string('=', 56));

            Console.WriteLine($"{"Grand Total",-16} {"",10} " +
                              $"{Cars.Count,8} " +
                              $"{Cars.Count(c => c.Status == CarStatus.Available),10} " +
                              $"{Cars.Count(c => c.Status == CarStatus.Rented),8}");
        }

        private void CarSummary()
        {
            Console.WriteLine("\n===== CAR SUMMARY =====");

            // 1. จังหวัดที่มีรถยนต์มากที่สุด
            var provinces = Cars
                .GroupBy(c => c.Province)
                .ToList();

            int maxProvince = provinces.Max(g => g.Count());

            Console.WriteLine("\nMost Cars Province");

            foreach (var g in provinces.Where(g => g.Count() == maxProvince))
            {
                Console.WriteLine($"{g.Key} : {g.Count()} Cars");
            }

            // 2. ประเภทรถยนต์ที่พร้อมให้บริการมากที่สุด
            var types = Cars
                .Where(c => c.Status == CarStatus.Available)
                .GroupBy(c => c.Type)
                .ToList();

            Console.WriteLine("\nMost Available Type");

            if (types.Count > 0)
            {
                int maxAvailable = types.Max(g => g.Count());

                foreach (var g in types.Where(g => g.Count() == maxAvailable))
                {
                    Console.WriteLine($"{g.Key} : {g.Count()} Cars");
                }
            }
            else
            {
                Console.WriteLine("No available cars.");
            }

            // 3. รถยนต์ที่มีปีผลิตเก่าที่สุด
            int minYear = Cars.Min(c => c.Year);

            Console.WriteLine($"\nOldest Cars ({minYear})");

            foreach (var c in Cars.Where(c => c.Year == minYear))
            {
                Console.WriteLine($"{c.Id} {c.Name} {c.Type} {c.Province}");
            }

            // 4. รถยนต์ที่มีปีผลิตใหม่ที่สุด
            int maxYear = Cars.Max(c => c.Year);

            Console.WriteLine($"\nNewest Cars ({maxYear})");

            foreach (var c in Cars.Where(c => c.Year == maxYear))
            {
                Console.WriteLine($"{c.Id} {c.Name} {c.Type} {c.Province}");
            }
        }

        public void RentalReport()
        {
            var items = Customers
                .SelectMany(c => c.Items)
                .ToList();

            if (items.Count == 0)
            {
                Console.WriteLine("No rental data.");
                return;
            }

            ReportByType(items);
            ReportByQuarter(items);
            RentalSummary(items);
        }

        private void ReportByType(List<RentalItem> items)
        {
            Console.WriteLine("\n===== RENTAL REPORT BY TYPE =====");

            Console.WriteLine($"{"Type",-10} {"Count",6} {"Days",6} " +
                              $"{"Sum Net",14} {"Sum Fine",14} {"Revenue",14}");

            var groups = items
                .GroupBy(p => p.Type)
                .OrderByDescending(g => g.Sum(p => p.Revenue))
                .ThenBy(g => g.Key.ToString());

            foreach (var g in groups)
            {
                Console.WriteLine($"{g.Key,-10} {g.Count(),6} " +
                                  $"{g.Sum(p => p.Days),6} " +
                                  $"{g.Sum(p => p.Net),14:N2} " +
                                  $"{g.Sum(p => p.Fine),14:N2} " +
                                  $"{g.Sum(p => p.Revenue),14:N2}");
            }

            Console.WriteLine(new string('-', 69));

            Console.WriteLine($"{"Total",-10} {items.Count,6} " +
                              $"{items.Sum(p => p.Days),6} " +
                              $"{items.Sum(p => p.Net),14:N2} " +
                              $"{items.Sum(p => p.Fine),14:N2} " +
                              $"{items.Sum(p => p.Revenue),14:N2}");
        }

        private void ReportByQuarter(List<RentalItem> items)
        {
            Console.WriteLine("\n===== QUARTERLY RENTAL REPORT =====");

            Console.WriteLine($"{"Quarter",-10} {"Month",-8} " +
                              $"{"Member",8} {"General",8} " +
                              $"{"Count All",10} {"Revenue",14}");

            for (int q = 1; q <= 4; q++)
            {
                var group = items
                    .Where(p => p.Customer.Quarter == q)
                    .ToList();

                int member = group.Count(p =>
                    p.Customer.Type == MemberType.Member);

                int general = group.Count(p =>
                    p.Customer.Type == MemberType.General);

                string month = $"{q * 3 - 2}-{q * 3}";

                Console.WriteLine($"{"Q" + q,-10} {month,-8} " +
                                  $"{member,8} {general,8} " +
                                  $"{group.Count,10} " +
                                  $"{group.Sum(p => p.Revenue),14:N2}");
            }

            Console.WriteLine(new string('-', 63));

            Console.WriteLine($"{"Total",-10} {"",8} " +
                              $"{items.Count(p => p.Customer.Type == MemberType.Member),8} " +
                              $"{items.Count(p => p.Customer.Type == MemberType.General),8} " +
                              $"{items.Count,10} " +
                              $"{items.Sum(p => p.Revenue),14:N2}");
        }

        private void RentalSummary(List<RentalItem> items)
        {
            Console.WriteLine("\n===== RENTAL SUMMARY =====");

            // 1. รถยนต์ที่ถูกเช่ามากที่สุด 3 อันดับ
            Console.WriteLine("\nTop 3 Rented Cars");

            var topCars = items
                .GroupBy(p => p.Car.Id)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .Take(3);

            foreach (var g in topCars)
            {
                Console.WriteLine($"{g.Key} : {g.Count()} Times");
            }

            // 2. ลูกค้าที่มียอดเงินรวมสูงที่สุด 3 อันดับ
            Console.WriteLine("\nTop 3 Customers");

            var topCustomers = Customers
                .OrderByDescending(c => Math.Round(c.TotalRevenue, 2))
                .ThenBy(c => c.Id)
                .Take(3);

            foreach (var c in topCustomers)
            {
                Console.WriteLine($"{c.Id} : {c.TotalRevenue:N2}");
            }

            // 3. เดือนที่มียอดเงินรวมสูงที่สุดและต่ำที่สุด
            var months = items
                .GroupBy(p => p.Customer.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = Math.Round(g.Sum(p => p.Revenue), 2)
                })
                .OrderBy(g => g.Month)
                .ToList();

            double maxRevenue = months.Max(g => g.Revenue);
            double minRevenue = months.Min(g => g.Revenue);

            Console.WriteLine("\nBest Month");

            foreach (var g in months.Where(g => g.Revenue == maxRevenue))
            {
                Console.WriteLine($"Month {g.Month} : {g.Revenue:N2}");
            }

            Console.WriteLine("\nWorst Month");

            foreach (var g in months.Where(g => g.Revenue == minRevenue))
            {
                Console.WriteLine($"Month {g.Month} : {g.Revenue:N2}");
            }
        }
    }
}
