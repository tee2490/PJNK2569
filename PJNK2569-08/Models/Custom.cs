using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_08.Models
{
    public enum CustomerType
    {
        General,
        Member
    }

    public class Customer
    {
        public int Id { get; set; }
        public CustomerType CustomerType { get; set; }
        public int Month { get; set; }
        public int Days { get; set; }

        public List<RentalItem> Items { get; set; } = new();

        public int Quarter => (Month - 1) / 3 + 1;

        public double DiscountRate => CustomerType switch
        {
            CustomerType.General => Days >= 4 ? 0.05 : 0,
            CustomerType.Member => Days >= 4 ? 0.10 : 0.05,
            _ => 0
        };

        public double Total => Items.Sum(p => p.Amount);

        public double Discount => Total * DiscountRate;

        public double Net => Total - Discount;
    }

    public class RentalItem
    {
        public Customer Customer { get; set; } = null!;
        public Equipment Equipment { get; set; } = null!;
        public int Quantity { get; set; }

        public double Amount =>
            Equipment.Rate * Quantity * Customer.Days;
    }
}
