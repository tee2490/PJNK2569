namespace PJNK2569_01.Models
{
    public class Beverage
    {
        public string Id { get; set; } = string.Empty;

        public string Name => $"Drink-{Id}";

        public BeverageTypes Type { get; set; }

        public double Price { get; set; }
    }

    public enum BeverageTypes
    {
        Coffee,
        Tea,
        Milk,
        Juice
    }
}