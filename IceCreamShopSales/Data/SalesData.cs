using IceCreamShopSales.Models;
using System.Globalization;

namespace IceCreamShopSales.Data
{
    public class SalesData
    {
        public List<SaleRecord> ValidRecords { get; } = new List<SaleRecord>();


        public List<string> ErrorLogs { get; } = new List<string>();
        public SalesData()
        {
            var rawData = new List<SaleRecord>
            {

                new SaleRecord { Date = "2019-01-01", SKU = "Death by Chocolate", UnitPrice = 180, Quantity = 5, TotalPrice = 900 },
            new SaleRecord { Date = "2019-01-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 1, TotalPrice = 150 },
            new SaleRecord { Date = "2019-01-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 1, TotalPrice = 150 },
            new SaleRecord { Date = "2019-01-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 3, TotalPrice = 450 },
            new SaleRecord { Date = "2019-01-01", SKU = "Death by Chocolate", UnitPrice = 180, Quantity = 1, TotalPrice = 180 },
            new SaleRecord { Date = "2019-01-01", SKU = "Vanilla Double Scoop", UnitPrice = 80, Quantity = 3, TotalPrice = 240 },
            new SaleRecord { Date = "2019-01-01", SKU = "Butterscotch Single Scoop", UnitPrice = 60, Quantity = 5, TotalPrice = 300 },
            new SaleRecord { Date = "2019-01-01", SKU = "Vanilla Single Scoop", UnitPrice = 50, Quantity = 5, TotalPrice = 250 },
            new SaleRecord { Date = "2019-01-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 5, TotalPrice = 750 },
            new SaleRecord { Date = "2019-01-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 3, TotalPrice = 360 },
            new SaleRecord { Date = "2019-01-01", SKU = "Butterscotch Single Scoop", UnitPrice = 60, Quantity = 5, TotalPrice = 300 },
            new SaleRecord { Date = "2019-01-01", SKU = "Chocolate Europa Double Scoop", UnitPrice = 100, Quantity = 1, TotalPrice = 100 },
            new SaleRecord { Date = "2019-01-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 2, TotalPrice = 240 },
            new SaleRecord { Date = "2019-01-01", SKU = "Caramel Crunch Single Scoop", UnitPrice = 70, Quantity = 4, TotalPrice = 280 },
            new SaleRecord { Date = "2019-01-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 2, TotalPrice = 240 },
            new SaleRecord { Date = "2019-01-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 4, TotalPrice = 480 },
            new SaleRecord { Date = "2019-01-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 2, TotalPrice = 240 },
            new SaleRecord { Date = "2019-01-01", SKU = "Cafe Caramel", UnitPrice = 160, Quantity = 5, TotalPrice = 800 },
            new SaleRecord { Date = "2019-01-01", SKU = "Vanilla Double Scoop", UnitPrice = 80, Quantity = 4, TotalPrice = 320 },
            new SaleRecord { Date = "2019-01-01", SKU = "Butterscotch Single Scoop", UnitPrice = 60, Quantity = 3, TotalPrice = 180 },

            new SaleRecord { Date = "2019-02-01", SKU = "Butterscotch Single Scoop", UnitPrice = 60, Quantity = 3, TotalPrice = 180 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Single Scoop", UnitPrice = 50, Quantity = 2, TotalPrice = 100 },
            new SaleRecord { Date = "2019-02-01", SKU = "Butterscotch Single Scoop", UnitPrice = 60, Quantity = 3, TotalPrice = 180 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Double Scoop", UnitPrice = 80, Quantity = 1, TotalPrice = 80 },
            new SaleRecord { Date = "2019-02-01", SKU = "Death by Chocolate", UnitPrice = 180, Quantity = 2, TotalPrice = 360 },
            new SaleRecord { Date = "2019-02-01", SKU = "Cafe Caramel", UnitPrice = 160, Quantity = 2, TotalPrice = 320 },
            new SaleRecord { Date = "2019-02-01", SKU = "Pista Single Scoop", UnitPrice = 60, Quantity = 3, TotalPrice = 180 },
            new SaleRecord { Date = "2019-02-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 2, TotalPrice = 240 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Single Scoop", UnitPrice = 50, Quantity = 3, TotalPrice = 150 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Single Scoop", UnitPrice = 50, Quantity = 5, TotalPrice = 250 },
            new SaleRecord { Date = "2019-02-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 1, TotalPrice = 150 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Single Scoop", UnitPrice = 50, Quantity = 4, TotalPrice = 200 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Double Scoop", UnitPrice = 80, Quantity = 3, TotalPrice = 240 },
            new SaleRecord { Date = "2019-02-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 1, TotalPrice = 150 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Double Scoop", UnitPrice = 80, Quantity = 5, TotalPrice = 400 },
            new SaleRecord { Date = "2019-02-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 5, TotalPrice = 600 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Double Scoop", UnitPrice = 80, Quantity = 2, TotalPrice = 160 },
            new SaleRecord { Date = "2019-02-01", SKU = "Vanilla Double Scoop", UnitPrice = 80, Quantity = 3, TotalPrice = 240 },
            new SaleRecord { Date = "2019-02-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 5, TotalPrice = 600 },
            new SaleRecord { Date = "2019-02-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 5, TotalPrice = 750 },
            new SaleRecord { Date = "2019-03-01", SKU = "Vanilla Single Scoop", UnitPrice = 50, Quantity = 5, TotalPrice = 250 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 5, TotalPrice = 750 },
            new SaleRecord { Date = "2019-03-01", SKU = "Pista Single Scoop", UnitPrice = 60, Quantity = 1, TotalPrice = 60 },
            new SaleRecord { Date = "2019-03-01", SKU = "Butterscotch Single Scoop", UnitPrice = 60, Quantity = 2, TotalPrice = 120 },
            new SaleRecord { Date = "2019-03-01", SKU = "Vanilla Double Scoop", UnitPrice = 80, Quantity = 1, TotalPrice = 80 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cafe Caramel", UnitPrice = 160, Quantity = 1, TotalPrice = 160 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 5, TotalPrice = 750 },
            new SaleRecord { Date = "2019-03-01", SKU = "Trilogy", UnitPrice = 160, Quantity = 5, TotalPrice = 800 },
            new SaleRecord { Date = "2019-03-01", SKU = "Butterscotch Single Scoop", UnitPrice = 60, Quantity = 3, TotalPrice = 180 },
            new SaleRecord { Date = "2019-03-01", SKU = "Death by Chocolate", UnitPrice = 180, Quantity = 2, TotalPrice = 360 },
            new SaleRecord { Date = "2019-03-01", SKU = "Butterscotch Single Scoop", UnitPrice = 60, Quantity = 1, TotalPrice = 60 },
            new SaleRecord { Date = "2019-03-01", SKU = "Hot Chocolate Fudge", UnitPrice = 120, Quantity = 3, TotalPrice = 360 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 2, TotalPrice = 300 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 2, TotalPrice = 300 },
            new SaleRecord { Date = "2019-03-01", SKU = "Vanilla Single Scoop", UnitPrice = 50, Quantity = 4, TotalPrice = 100 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cafe Caramel", UnitPrice = 160, Quantity = 0, TotalPrice = 160 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 5, TotalPrice = 750 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cafe Caramel", UnitPrice = 160, Quantity = 5, TotalPrice = 800 },
            new SaleRecord { Date = "2019-03-01", SKU = "Almond Fudge", UnitPrice = 150, Quantity = 1, TotalPrice = 150 },
            new SaleRecord { Date = "2019-03-01", SKU = "Cake Fudge", UnitPrice = 150, Quantity = 1, TotalPrice = 150 }
            };


            for (int i = 0; i < rawData.Count; i++)
            {
                var row = rawData[i];
                bool isValid = true;
                string rowIdentifier = $"Row {i + 1} ({row.SKU})";


                if (!DateTime.TryParseExact(row.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                {
                    ErrorLogs.Add($"{rowIdentifier}: Malformed Date '{row.Date}'. Expected yyyy-MM-dd.");
                    isValid = false;
                }


                if (row.UnitPrice < 0)
                {
                    ErrorLogs.Add($"{rowIdentifier}: Unit Price cannot be negative.");
                    isValid = false;
                }


                if (row.Quantity < 1)
                {
                    ErrorLogs.Add($"{rowIdentifier}: Quantity must be at least 1.");
                    isValid = false;
                }

                if (row.TotalPrice < 0)
                {
                    ErrorLogs.Add($"{rowIdentifier}: Total Price cannot be negative.");
                    isValid = false;
                }


                if (row.UnitPrice * row.Quantity != row.TotalPrice)
                {
                    ErrorLogs.Add($"{rowIdentifier}: Math mismatch. {row.UnitPrice} * {row.Quantity} != {row.TotalPrice}.");
                    isValid = false;
                }


                if (isValid)
                {
                    ValidRecords.Add(row);
                }
            }


        }
    }
}
