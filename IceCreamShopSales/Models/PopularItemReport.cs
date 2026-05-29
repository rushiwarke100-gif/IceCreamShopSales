namespace IceCreamShopSales.Models
{
    public class PopularItemReport
    {
        public string Month { get; set; }
        public string ItemName { get; set; }
        public int TotalQuantitySold { get; set; }
        public int MinOrderSize { get; set; }
        public int MaxOrderSize { get; set; }
        public double AverageOrderSize { get; set; }
    }
}
