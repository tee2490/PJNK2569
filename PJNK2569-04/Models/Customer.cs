using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace PJNK2569_04.Models
{
    public class Customer
    {
        public string Id { get; set; } = "";
        public MemberType Type { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public double DiscountRate => Type == MemberType.Member ? 0.10 : 0;

        public int TotalQty => Items.Sum(p => p.Qty);
        public double TotalAmount => Items.Sum(p => p.Amount);
        public double TotalDiscount => Items.Sum(p => p.Discount);
        public double TotalNet => Items.Sum(p => p.Net);
    }

    public enum MemberType
    {
        Member,
        General
    }

    public class OrderItem
    {
        public Customer Customer { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public int Qty { get; set; }

        public double Amount => Product.Price * Qty;
        public double Discount => Amount * Customer.DiscountRate;
        public double Net => Amount - Discount;
    }
}
