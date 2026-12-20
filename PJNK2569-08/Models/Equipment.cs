using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_08.Models
{
    public enum EquipmentType
    {
        Football,
        Badminton,
        Tennis,
        Basketball
    }

    public enum Branch
    {
        Kanchanaburi,
        Ratchaburi,
        NakhonPathom
    }

    public class Equipment
    {
        public int Id { get; set; }
        public string Name => $"{Type}-{Id}";
        public EquipmentType Type { get; set; }
        public Branch Branch { get; set; }
        public double Rate { get; set; }
        public int Quantity { get; set; }

        public double PotentialIncome => Rate * Quantity;
    }
}
