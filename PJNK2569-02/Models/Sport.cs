using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_02.Models
{
    public class Sport
    {
        public string Id { get; set; } = string.Empty;

        public string Name => $"Sport-{Id}";

        public SportTypes Type { get; set; }

        public Zones Zone { get; set; }

        public double Rate => Type switch
        {
            SportTypes.Football => 500,
            SportTypes.Badminton => 150,
            SportTypes.Tennis => 200,
            SportTypes.Basketball => 300,
            _ => 0
        };
    }

    public enum SportTypes
    {
        Football,
        Badminton,
        Tennis,
        Basketball
    }

    public enum Zones
    {
        A,
        B,
        C
    }
}
