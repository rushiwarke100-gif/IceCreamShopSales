namespace IceCreamShopSales.Models
{
    public class Item
    {
        public int TotalQuantity { get; set; }
        public int TotalRevenue { get; set; }
        public int OrderCount { get; set; }
        public int MinOrder { get; set; } = int.MaxValue;
        public int MaxOrder { get; set; } = int.MinValue;
        public double AvgOrder => OrderCount == 0 ? 0 : (double)TotalQuantity / OrderCount;
    }
}
