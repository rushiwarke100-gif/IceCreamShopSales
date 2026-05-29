using IceCreamShopSales.Models;

namespace IceCreamShopSales.Interfaces
{
    public interface ISalesService
    {
        long GetTotalStoreSales();

        Dictionary<string, long> GetMonthlySales();

        List<PopularItemReport> GetMostPopularItemsPerMonth();

        List<ItemGrowth> GetMonthToMonthGrowth();

        Dictionary<string, ItemMostRevenue> GetMostRevItem();
    }
}
