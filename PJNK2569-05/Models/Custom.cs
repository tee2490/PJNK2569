using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace PJNK2569_05.Models
{
    public class Customer
    {
        public string Id { get; set; } = "";
        public MemberType Type { get; set; }
        public Period Period { get; set; }

        public List<RentalItem> Items { get; set; } = new List<RentalItem>();

        public double DiscountRate => Type == MemberType.Member ? 0.10 : 0;
        public double ExtraRate => Period == Period.Evening ? 0.20 : 0;

        public int TotalHours => Items.Sum(p => p.Hours);
        public double TotalAmount => Items.Sum(p => p.Amount);
        public double TotalDiscount => Items.Sum(p => p.Discount);
        public double TotalExtra => Items.Sum(p => p.Extra);
        public double TotalNet => Items.Sum(p => p.Net);
    }

    public enum MemberType
    {
        Member,
        General
    }

    public enum Period
    {
        Morning,
        Afternoon,
        Evening
    }

    public class RentalItem
    {
        public Customer Customer { get; set; } = null!;
        public Bicycle Bicycle { get; set; } = null!;
        public int Hours { get; set; }

        public double Amount => Bicycle.Rate * Hours;
        public double Discount => Amount * Customer.DiscountRate;
        public double Extra => Amount * Customer.ExtraRate;
        public double Net => Amount - Discount + Extra;
    }
}
