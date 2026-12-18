using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_04.Models
{
    public class Product
    {
        public string Id { get; set; } = "";
        public BakeryType Type { get; set; }
        public double Price { get; set; }
    }

    public enum BakeryType
    {
        Bread,
        Cake,
        Cookie
    }

}
