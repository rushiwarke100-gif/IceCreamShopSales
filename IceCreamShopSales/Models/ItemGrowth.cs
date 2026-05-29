namespace IceCreamShopSales.Models
{
    public class ItemGrowth
    {
        public string ItemName { get; set; }
        public string Month { get; set; }
        public long CurrentMonthSales { get; set; }
        public long PreviousMonthSales { get; set; }

       
        public double GrowthPercentage { get; set; }
    }
}
