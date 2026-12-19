using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace PJNK2569_03.Models
{
    public class Customer
    {
        public string Id { get; init; } = "";
        public MemberType Type { get; init; }
        public int Month { get; init; }

        public List<RentalItem> Items { get; } = new List<RentalItem>();

        public double DiscountRate => Type == MemberType.Member ? 0.05 : 0;

        public int Quarter => (Month - 1) / 3 + 1;

        public int TotalDays => Items.Sum(p => p.Days);
        public double TotalAmount => Items.Sum(p => p.Amount);
        public double TotalDiscount => Items.Sum(p => p.Discount);
        public double TotalVAT => Items.Sum(p => p.VAT);
        public double TotalNet => Items.Sum(p => p.Net);

        public double TotalFine => Items.Sum(p => p.Fine);
        public double TotalRevenue => Items.Sum(p => p.Revenue);
    }

    public enum MemberType
    {
        Member,
        General
    }

    public class RentalItem
    {
        public Customer Customer { get; init; } = null!;
        public Car Car { get; init; } = null!;

        // Snapshot Data
        public CarType Type { get; init; }
        public Province Province { get; init; }
        public double Rate { get; init; }

        public int Days { get; init; }

        // Rental Calculation
        public double DayDiscountRate => Days switch
        {
            >= 7 => 0.10,
            >= 4 => 0.05,
            _ => 0
        };

        public double Amount => Rate * Days;

        public double Discount => Amount *
            (DayDiscountRate + Customer.DiscountRate);

        public double VAT => (Amount - Discount) * 0.07;

        public double Net => Amount - Discount + VAT;

        // Return Car
        public bool IsReturned { get; set; }
        public int LateDays { get; set; }

        public double Fine => Rate * 1.5 * LateDays;

        public double Revenue => Net + Fine;
    }
}
