using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_05.Models
{
    public class Bicycle
    {
        public string Id { get; set; } = "";
        public BicycleType Type { get; set; }
        public BicycleGrade Grade { get; set; }

        public double BaseRate => Type switch
        {
            BicycleType.Standard => 30,
            BicycleType.Mountain => 50,
            BicycleType.Electric => 80,
            _ => 0
        };

        public double Rate => BaseRate +
            (Grade == BicycleGrade.Premium ? 10 : 0);
    }

    public enum BicycleType
    {
        Standard,
        Mountain,
        Electric
    }

    public enum BicycleGrade
    {
        Normal,
        Premium
    }
}
