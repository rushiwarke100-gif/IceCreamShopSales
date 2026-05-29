namespace IceCreamShopSales.Models
{
    public class SaleRecord
    {
        public string Date { get; set; } 
        public string SKU { get; set; }
        public int UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int TotalPrice { get; set; }
    }
}
