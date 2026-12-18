using System.Collections.Generic;
using System.Linq;

namespace PJNK2569_02.Models
{
    public class Customer
    {
        public string Id { get; set; } = string.Empty;

        public MemberTypes MemberType { get; set; }

        public Days Day { get; set; }

        public List<Transaction> Transactions { get; set; } = new();

        public int TotalHours => Transactions.Sum(t => t.Hours);

        public double TotalAmount => Transactions.Sum(t => t.Amount);

        public double TotalDiscount => Transactions.Sum(t => t.Discount);

        public double TotalExtra => Transactions.Sum(t => t.Extra);

        public double TotalNet => Transactions.Sum(t => t.Net);
    }

    public class Transaction
    {
        public string SportId { get; set; } = string.Empty;

        public SportTypes Type { get; set; }

        public double Rate { get; set; }

        public int Hours { get; set; }

        public Customer Customer { get; set; } = null!;

        public double Amount => Rate * Hours;

        public double Discount => Customer.MemberType == MemberTypes.Member
            ? Amount * 0.10 : 0;

        public double Extra => Customer.Day == Days.Sat ||
                               Customer.Day == Days.Sun
            ? Amount * 0.20 : 0;

        public double Net => Amount - Discount + Extra;
    }

    public enum MemberTypes
    {
        Member,
        General
    }

    public enum Days
    {
        Mon,
        Tue,
        Wed,
        Thu,
        Fri,
        Sat,
        Sun
    }
}