using IceCreamShopSales.Models;

namespace IceCreamShopSales.Interfaces
{
    public interface ISalesRepository
    {
        List<SaleRecord> GetAllSales();
    }
}
