using IceCreamShopSales.Interfaces;
using IceCreamShopSales.Models;

namespace IceCreamShopSales.Services
{
    public class SalesService : ISalesService
    {
        private readonly ISalesRepository _salesRepository;

       
        public SalesService(ISalesRepository salesRepository)
        {
            _salesRepository = salesRepository;
        }
        public long GetTotalStoreSales()
        {
            List<SaleRecord> records = _salesRepository.GetAllSales();
            long Total = 0;

            foreach (SaleRecord record in records)
            {
                Total += record.TotalPrice;

            }

            return Total;
        }

        public Dictionary<string,long> GetMonthlySales()
        {
            Dictionary<string, long> sales = new Dictionary<string, long>();

            List<SaleRecord> records = _salesRepository.GetAllSales();

            foreach (var record in records)
            {
                
                
                DateTime date = DateTime.Parse(record.Date);
                string monthKey = date.ToString("MMM");




                if (!sales.ContainsKey(monthKey))
                {
                    sales[monthKey] = 0;
                }

             
                sales[monthKey] += record.TotalPrice;
            }

            return sales;


        }

        public List<PopularItemReport> GetMostPopularItemsPerMonth()
        {
            var stats = new Dictionary<string, Dictionary<string, Item>>();
            List<SaleRecord> records = _salesRepository.GetAllSales();

            foreach (var record in records)
            {
                string month = DateTime.Parse(record.Date).ToString("MMM");
                if (!stats.ContainsKey(month))
                    stats[month] = new Dictionary<string, Item>();

                if (!stats[month].ContainsKey(record.SKU))
                    stats[month][record.SKU] = new Item();

                var stastData = stats[month][record.SKU];
                stastData.TotalQuantity += record.Quantity;
                stastData.OrderCount++;

                if (record.Quantity < stastData.MinOrder)
                    stastData.MinOrder = record.Quantity;
                if (record.Quantity > stastData.MaxOrder)
                    stastData.MaxOrder = record.Quantity;

            }

            var finalReports = new List<PopularItemReport>();

            foreach (var monthMap in stats)
            {
                string currentMonth = monthMap.Key;
                string mostPopularItem = "";
                int highestQuantity = -1;

                foreach (var itemMap in monthMap.Value)
                {
                    if (itemMap.Value.TotalQuantity > highestQuantity)
                    {
                        highestQuantity = itemMap.Value.TotalQuantity;
                        mostPopularItem = itemMap.Key;
                    }
                }

                var winningStats = monthMap.Value[mostPopularItem];


                finalReports.Add(new PopularItemReport
                {
                    Month = currentMonth,
                    ItemName = mostPopularItem,
                    TotalQuantitySold = winningStats.TotalQuantity,
                    MinOrderSize = winningStats.MinOrder,
                    MaxOrderSize = winningStats.MaxOrder,
                    AverageOrderSize = Math.Round(winningStats.AvgOrder, 0)
                });



            }
            return finalReports;
        }




        public Dictionary<string, ItemMostRevenue> GetMostRevItem() 
        {
            List<SaleRecord> records = _salesRepository.GetAllSales();

            var MostRevItem = new Dictionary<string, ItemMostRevenue>();
            var MostRevItemPerMonth = new Dictionary<string, ItemMostRevenue>();

            foreach (var record in records)
            {
                DateTime date = DateTime.Parse(record.Date);
                string month = date.ToString("MMM");
                if (!MostRevItem.ContainsKey(month))
                {
                    MostRevItem[month] = new ItemMostRevenue();
                    var data = MostRevItem[month];
                    data.ItemName = record.SKU;
                    data.TotalRevenue = record.TotalPrice;

                }
                else {
                    var data = MostRevItem[month];
                    data.TotalRevenue   += record.TotalPrice;
                }

            }

            foreach (var record in MostRevItem)
            {
               

                if (!MostRevItemPerMonth.ContainsKey(record.Key))
                {
                    
                    MostRevItemPerMonth[record.Key] = record.Value;
                }
                else
                {
                   
                    long newRevenue = record.Value.TotalRevenue;
                    long oldWinningRevenue = MostRevItemPerMonth[record.Key].TotalRevenue;

                   
                    if (newRevenue > oldWinningRevenue)
                    {
                        
                        MostRevItemPerMonth[record.Key] = record.Value;
                    }
                 
                }
            }


            return MostRevItemPerMonth;
        }

        


        public List<ItemGrowth> GetMonthToMonthGrowth()
        {
            List<SaleRecord> records = _salesRepository.GetAllSales();

            var itemSalesTimeline = new Dictionary<string, Dictionary<string, long>>();

        
            var masterCalendar = new List<string>();

            foreach (var record in records)
            {


                
                string month = record.Date.Substring(0, 7);
                string sku = record.SKU;

                
                if (!masterCalendar.Contains(month))
                {
                    masterCalendar.Add(month);
                }

                if (!itemSalesTimeline.ContainsKey(sku))
                {
                    itemSalesTimeline[sku] = new Dictionary<string, long>();
                }

                if (!itemSalesTimeline[sku].ContainsKey(month))
                {
                    itemSalesTimeline[sku][month] = 0;
                }

                itemSalesTimeline[sku][month] += record.TotalPrice;
            }

            
            masterCalendar.Sort();

            var finalReports = new List<ItemGrowth>();

            foreach (var itemMap in itemSalesTimeline)
            {
                string currentItem = itemMap.Key;
                var monthsData = itemMap.Value;

                long previousSales = 0;

               
                for (int i = 0; i < masterCalendar.Count; i++)
                {
                    string currentMonth = masterCalendar[i];

                    long currentSales = 0;
                    if (monthsData.ContainsKey(currentMonth))
                    {
                        currentSales = monthsData[currentMonth];
                    }

                    double growth = 0;

                    if (i > 0)
                    {
                        if (previousSales > 0)
                        {
                            growth = ((double)(currentSales - previousSales) / previousSales) * 100;
                        }
                        else if (previousSales == 0 && currentSales > 0)
                        {
                            growth = 100; 
                        }
                        else if (previousSales > 0 && currentSales == 0)
                        {
                            growth = -100; 
                        }
                    }

                   
                    string friendlyMonthName = DateTime.Parse(currentMonth + "-01").ToString("MMM");

                    finalReports.Add(new ItemGrowth
                    {
                        ItemName = currentItem,
                        Month = friendlyMonthName,
                        CurrentMonthSales = currentSales,
                        PreviousMonthSales = previousSales,
                        GrowthPercentage = Math.Round(growth, 2)
                    });

                    previousSales = currentSales;
                }
            }

            return finalReports;
        }







       


























    }
}


