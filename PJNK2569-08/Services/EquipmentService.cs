using PJNK2569_08.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_08.Services
{
    public class EquipmentService : IEquipmentService
    {
        List<Equipment> Equipments = new List<Equipment>();
        List<Customer> Customers = new List<Customer>();
        Random Rnd = new Random();

        private double GetRate(EquipmentType type)
        {
            return type switch
            {
                EquipmentType.Football => Rnd.Next(30, 51),
                EquipmentType.Badminton => Rnd.Next(40, 61),
                EquipmentType.Tennis => Rnd.Next(50, 81),
                EquipmentType.Basketball => Rnd.Next(30, 61),
                _ => 0
            };
        }

        public void Mock()
        {
            Equipments.Clear();
            Customers.Clear();

            int n = Rnd.Next(10, 16);

            for (int i = 1; i <= n; i++)
            {
                var type = (EquipmentType)Rnd.Next(4);

                Equipments.Add(new Equipment
                {
                    Id = i,
                    Type = type,
                    Branch = (Branch)Rnd.Next(3),
                    Rate = GetRate(type),
                    Quantity = Rnd.Next(5, 11)
                });
            }
        }

        public void Display()
        {
            if (Equipments.Count == 0)
            {
                Console.WriteLine("No equipment data.");
                return;
            }

            Console.WriteLine($"{"Id",4} {"Name",-18} {"Type",-12} " +
                              $"{"Branch",-15} {"Rate",10} {"Quantity",10}");

            foreach (var p in Equipments.OrderBy(p => p.Id))
            {
                Console.WriteLine($"{p.Id,4} {p.Name,-18} {p.Type,-12} " +
                                  $"{p.Branch,-15} {p.Rate,10:N2} " +
                                  $"{p.Quantity,10}");
            }
        }

        public void EquipmentReport()
        {
            if (Equipments.Count == 0)
            {
                Console.WriteLine("No equipment data.");
                return;
            }

            ReportPotentialIncome();
            ReportByType();
        }

        private void ReportPotentialIncome()
        {
            Console.WriteLine("\n===== POTENTIAL INCOME REPORT =====");

            Console.WriteLine($"{"Id",4} {"Name",-18} {"Rate",10} " +
                              $"{"Quantity",10} {"PotentialIncome",16}");

            var result = Equipments
                .OrderByDescending(p => p.PotentialIncome)
                .ThenBy(p => p.Id);

            foreach (var p in result)
            {
                Console.WriteLine($"{p.Id,4} {p.Name,-18} {p.Rate,10:N2} " +
                                  $"{p.Quantity,10} {p.PotentialIncome,16:N2}");
            }

            Console.WriteLine(new string('-', 62));

            Console.WriteLine($"{"Total",-34} " +
                              $"{Equipments.Sum(p => p.Quantity),10} " +
                              $"{Equipments.Sum(p => p.PotentialIncome),16:N2}");
        }

        private void ReportByType()
        {
            Console.WriteLine("\n===== EQUIPMENT REPORT BY TYPE =====");

            Console.WriteLine($"{"Type",-12} {"Count",6} " +
                              $"{"TotalQuantity",14} {"AvgRate",10} " +
                              $"{"MaxRate",10} {"MinRate",10}");

            var groups = Equipments
                .GroupBy(p => p.Type)
                .OrderByDescending(g => g.Sum(p => p.Quantity))
                .ThenBy(g => g.Key.ToString());

            foreach (var g in groups)
            {
                Console.WriteLine($"{g.Key,-12} {g.Count(),6} " +
                                  $"{g.Sum(p => p.Quantity),14} " +
                                  $"{g.Average(p => p.Rate),10:N2} " +
                                  $"{g.Max(p => p.Rate),10:N2} " +
                                  $"{g.Min(p => p.Rate),10:N2}");
            }
        }

        public void Rent()
        {
            if (Equipments.Count < 3)
            {
                Console.WriteLine("Not enough equipment data.");
                return;
            }

            Customers.Clear();

            int n = Rnd.Next(5, 9);

            for (int i = 1; i <= n; i++)
            {
                var customer = new Customer
                {
                    Id = i,
                    CustomerType = (CustomerType)Rnd.Next(2),
                    Month = Rnd.Next(1, 13),
                    Days = Rnd.Next(1, 6)
                };

                var selected = Equipments
                    .OrderBy(p => Rnd.Next())
                    .Take(Rnd.Next(2, 4))
                    .ToList();

                foreach (var p in selected)
                {
                    customer.Items.Add(new RentalItem
                    {
                        Customer = customer,
                        Equipment = p,
                        Quantity = Rnd.Next(1, 4)
                    });
                }

                Customers.Add(customer);
            }

            DisplayRentals();
        }

        private void DisplayRentals()
        {
            foreach (var c in Customers.OrderBy(c => c.Id))
            {
                Console.WriteLine($"\nCustomer Id: {c.Id} | " +
                                  $"CustomerType: {c.CustomerType} | " +
                                  $"Month: {c.Month} | Days: {c.Days}");

                Console.WriteLine($"{"Name",-18} {"Rate",10} " +
                                  $"{"Quantity",10} {"Amount",12}");

                foreach (var p in c.Items)
                {
                    Console.WriteLine($"{p.Equipment.Name,-18} " +
                                      $"{p.Equipment.Rate,10:N2} " +
                                      $"{p.Quantity,10} " +
                                      $"{p.Amount,12:N2}");
                }

                Console.WriteLine(new string('-', 53));

                Console.WriteLine($"Total: {c.Total:N2}  " +
                                  $"Discount: {c.Discount:N2}  " +
                                  $"Net: {c.Net:N2}");
            }
        }

        public void RentalReport()
        {
            if (Customers.Count == 0)
            {
                Console.WriteLine("No rental data.");
                return;
            }

            var items = Customers
                .SelectMany(c => c.Items)
                .ToList();

            RentalByType(items);
            RentalByBranch(items);
            RentalByQuarter();
            RentalSummary(items);
        }

        private void RentalByType(List<RentalItem> items)
        {
            Console.WriteLine("\n===== RENTAL BY TYPE =====");

            Console.WriteLine($"{"Type",-15} {"Count",6} " +
                              $"{"TotalQuantity",14} {"TotalAmount",14} " +
                              $"{"AvgAmount",12}");

            var groups = items
                .GroupBy(p => p.Equipment.Type)
                .OrderByDescending(g => g.Sum(p => p.Amount))
                .ThenBy(g => g.Key.ToString());

            foreach (var g in groups)
            {
                Console.WriteLine($"{g.Key,-15} {g.Count(),6} " +
                                  $"{g.Sum(p => p.Quantity),14} " +
                                  $"{g.Sum(p => p.Amount),14:N2} " +
                                  $"{g.Average(p => p.Amount),12:N2}");
            }
        }

        private void RentalByBranch(List<RentalItem> items)
        {
            Console.WriteLine("\n===== RENTAL BY BRANCH =====");

            Console.WriteLine($"{"Branch",-15} {"Count",6} " +
                              $"{"TotalQuantity",14} {"TotalAmount",14}");

            var groups = items
                .GroupBy(p => p.Equipment.Branch)
                .OrderByDescending(g => g.Sum(p => p.Amount))
                .ThenBy(g => g.Key.ToString());

            foreach (var g in groups)
            {
                Console.WriteLine($"{g.Key,-15} {g.Count(),6} " +
                                  $"{g.Sum(p => p.Quantity),14} " +
                                  $"{g.Sum(p => p.Amount),14:N2}");
            }

            Console.WriteLine(new string('-', 52));

            Console.WriteLine($"{"Total",-15} {items.Count,6} " +
                              $"{items.Sum(p => p.Quantity),14} " +
                              $"{items.Sum(p => p.Amount),14:N2}");
        }

        private void RentalByQuarter()
        {
            Console.WriteLine("\n===== RENTAL BY QUARTER =====");

            Console.WriteLine($"{"Quarter",-10} {"Count",6} " +
                              $"{"TotalAmount",14} {"TotalDiscount",14} " +
                              $"{"TotalNet",14}");

            for (int q = 1; q <= 4; q++)
            {
                var group = Customers
                    .Where(c => c.Quarter == q)
                    .ToList();

                Console.WriteLine($"{"Q" + q,-10} {group.Count,6} " +
                                  $"{group.Sum(c => c.Total),14:N2} " +
                                  $"{group.Sum(c => c.Discount),14:N2} " +
                                  $"{group.Sum(c => c.Net),14:N2}");
            }

            Console.WriteLine(new string('-', 62));

            Console.WriteLine($"{"Total",-10} {Customers.Count,6} " +
                              $"{Customers.Sum(c => c.Total),14:N2} " +
                              $"{Customers.Sum(c => c.Discount),14:N2} " +
                              $"{Customers.Sum(c => c.Net),14:N2}");
        }

        private void RentalSummary(List<RentalItem> items)
        {
            Console.WriteLine("\n===== RENTAL SUMMARY =====");

            // Top Type
            var types = items
                .GroupBy(p => p.Equipment.Type)
                .Select(g => new
                {
                    Type = g.Key,
                    Total = g.Sum(p => p.Amount)
                })
                .ToList();

            double maxType = types.Max(p => p.Total);

            var topTypes = types
                .Where(p => p.Total == maxType)
                .Select(p => p.Type.ToString())
                .OrderBy(p => p);

            // Top Branch
            var branches = items
                .GroupBy(p => p.Equipment.Branch)
                .Select(g => new
                {
                    Branch = g.Key,
                    Total = g.Sum(p => p.Amount)
                })
                .ToList();

            double maxBranch = branches.Max(p => p.Total);

            var topBranches = branches
                .Where(p => p.Total == maxBranch)
                .Select(p => p.Branch.ToString())
                .OrderBy(p => p);

            // Top Quarter
            var quarters = Customers
                .GroupBy(c => c.Quarter)
                .Select(g => new
                {
                    Quarter = g.Key,
                    TotalNet = g.Sum(c => c.Net)
                })
                .ToList();

            double maxQuarter = quarters.Max(p => p.TotalNet);

            var topQuarters = quarters
                .Where(p => Math.Abs(p.TotalNet - maxQuarter) < 0.000001)
                .OrderBy(p => p.Quarter)
                .Select(p => $"Q{p.Quarter}");

            // Display Summary
            Console.WriteLine($"{"Count",-18}: {Customers.Count}");
            Console.WriteLine($"{"TotalQuantity",-18}: {items.Sum(p => p.Quantity)}");
            Console.WriteLine($"{"TotalNet",-18}: {Customers.Sum(c => c.Net):N2}");
            Console.WriteLine($"{"AvgNet",-18}: {Customers.Average(c => c.Net):N2}");

            Console.WriteLine($"{"TopType",-18}: {string.Join(", ", topTypes)}");
            Console.WriteLine($"{"TopBranch",-18}: {string.Join(", ", topBranches)}");
            Console.WriteLine($"{"TopQuarter",-18}: {string.Join(", ", topQuarters)}");
        }

    }
}
