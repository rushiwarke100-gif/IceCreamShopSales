using IceCreamShopSales.Interfaces;
using IceCreamShopSales.Models;
using IceCreamShopSales.Services;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace IceCreamShopSales.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _salesService;
     

        public SalesController(ISalesService salesService, ISalesRepository _salesRepository)
        {
            _salesService = salesService;
            
        }

        [HttpGet("TotalSales")]
        public IActionResult GetTotalSales()
        {
            

            long totalSales = _salesService.GetTotalStoreSales();

         
            return Ok(new
            {
                ReportName = "Total Store Sales",
                TotalRevenue = totalSales
            });

        }

        [HttpGet("MonthlySales")]
        public IActionResult GetMonthlySales() { 

            var sales=_salesService.GetMonthlySales();

            return Ok(sales);
        }


        [HttpGet("PopularItem")]
        public IActionResult GetWeeklySales()
        {
            var data=_salesService.GetMostPopularItemsPerMonth();

            return Ok(data);
        }

        [HttpGet("GrowthPercentage")]

        public IActionResult GetGrowthPercentage()
        {
            var data=_salesService.GetMonthToMonthGrowth();
            return Ok(data);
        }

        [HttpGet("MostRevItem")]

        public IActionResult GetMostRevnueItem()
        {
            var data = _salesService.GetMostRevItem();
            return Ok(data);
        }





    }      
}

/* Questions and their Answers
 
1)What was the most complex part of the assignment for you personally and
why?
-->The most challenging part of this assignment was calculating the month-to-month growth percentage.
Without the ability to use LINQ, the manual data manipulation required a lot of boilerplate code, which made the logic difficult to trace.
When my code wasn't producing the desired output, I consulted an AI to help explain the correct algorithmic approach. 
Once I fully understood the logic, I implemented it myself. The sheer number of lines required to do this without LINQ was definitely the biggest hurdle

2) Describe a bug you expect to hit while implementing this and how you would
debug it.
-->When implementing the Month-to-Month Growth feature, a major logical bug I anticipate is calculating the timeline out of order. 
Because Dictionaries do not guarantee order, the keys must be extracted and sorted into a Master Calendar. 
If the dates are formatted too early into their 3-letter abbreviations (e.g., "Jan", "Feb", "Mar") and 
then sorted, C# will sort them alphabetically resulting in an execution order of "Feb", "Jan", "Mar". 
This causes the growth algorithm to calculate backwards through time

The Fix: I fixed this by keeping the strings in a YYYY-MM format (like "2019-01") while sorting—since alphabetical sorting matches 
chronological time formatting perfectly—and only convert the string to "Jan" at the very end when building the final report object
 

3) Does your solution handle larger data sets without any performance
implications?
-->The Good (Speed): The code calculates the math incredibly fast because it is highly optimized. 
It only reads through the list of sales exactly one time.

The Bad (Memory): Right now, the code pulls every single row of data into the web server's RAM (memory)
before it starts doing the math. If the dataset grows to millions of rows, the server will run out of memory and crash.

The Fix: In a real-world scenario with massive data, I would fix this by using IQueryable or a Stored Procedure.
This forces the database itself to do the heavy lifting and math, rather than pulling all the data into the server's memory
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 */


