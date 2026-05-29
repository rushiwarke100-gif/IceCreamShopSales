using IceCreamShopSales.Data;
using IceCreamShopSales.Interfaces;
using IceCreamShopSales.Models;

namespace IceCreamShopSales.Repository
{
    public class SalesRepository: ISalesRepository
    {
        private readonly SalesData salesData;

        public SalesRepository(SalesData salesData)
        {
            
            this.salesData = salesData;
        }
        public List<SaleRecord> GetAllSales()
        {
            
            return salesData.ValidRecords;
        }


    }
}
