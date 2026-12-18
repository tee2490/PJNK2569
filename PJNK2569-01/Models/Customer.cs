namespace PJNK2569_01.Models
{
    public class Customer
    {
        public string Id { get; set; } = string.Empty;

        public MemberTypes MemberType { get; set; }

        public Periods Period { get; set; }

        public List<Order> Orders { get; set; } = new();

        public int TotalQty => Orders.Sum(o => o.Qty);

        public double TotalAmount => Orders.Sum(o => o.Amount);

        public double TotalDiscount => Orders.Sum(o => o.Discount);

        public double TotalNet => Orders.Sum(o => o.Net);
    }

    public class Order
    {
        public Beverage Beverage { get; set; } = null!;

        public Customer Customer { get; set; } = null!;

        public int Qty { get; set; }

        public double Amount => Beverage.Price * Qty;

        public double Discount => Customer.MemberType == MemberTypes.Member
            ? Amount * 0.10 : 0;

        public double Net => Amount - Discount;
    }

    public enum MemberTypes
    {
        Member,
        General
    }

    public enum Periods
    {
        Morning,
        Afternoon,
        Evening
    }
}