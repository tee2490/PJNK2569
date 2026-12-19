using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_03.Models
{
    public class Car
    {
        public string Id { get; set; } = "";
        public string Name => $"Car-{Id}";
        public CarType Type { get; set; }
        public Province Province { get; set; }
        public int Year { get; set; }
        public CarStatus Status { get; set; } = CarStatus.Available;

        public double Rate => Type switch
        {
            CarType.Economy => 800,
            CarType.Sedan => 1200,
            CarType.SUV => 1800,
            CarType.Van => 2500,
            _ => 0
        };
    }

    public enum CarType
    {
        Economy,
        Sedan,
        SUV,
        Van
    }

    public enum Province
    {
        Kanchanaburi,
        Ratchaburi,
        Nakhonpathom,
        Phetchaburi
    }

    public enum CarStatus
    {
        Available,
        Rented
    }
}
