# Ice Cream Shop Sales API 🍦

A robust .NET Core Web API designed to analyze and report on ice cream store sales data. This project demonstrates enterprise-level architecture, strict separation of concerns, and advanced algorithmic data processing **without the use of LINQ**.

## 🚀 Features

* **Total Store Sales:** Calculates the lifetime revenue of the store.
* **Monthly Sales Aggregation:** Groups and calculates total revenue on a month-by-month basis.
* **Most Popular Items:** Identifies the highest-selling item for each month, calculating the minimum, maximum, and average order sizes in a single algorithmic pass.
* **Month-to-Month Growth:** Tracks the percentage growth (or decline) of every individual item across a chronological timeline.
* **Startup Data Validation:** Implements a strict data sanitization pipeline on application startup to catch mathematical mismatches, negative values, and malformed dates before the API accepts requests.

## 🏗️ Architecture

This application follows a strict **"Thick Service, Thin Controller"** architecture, utilizing .NET's native Dependency Injection.

1. **Controllers (`SalesController`):** Strictly responsible for HTTP routing and returning responses. 
2. **Services (`SalesService`):** Contains 100% of the business logic and algorithmic calculations.
3. **Repositories (`SalesRepository`):** Acts as the data abstraction layer.
4. **Data Store (`SalesData`):** A Singleton service acting as an in-memory database. It runs a one-time validation script on startup to ensure the Service layer only interacts with mathematically perfect data.

## 🧠 Algorithmic Highlights

To meet strict performance and assignment constraints, this project **does not rely on LINQ** for its data processing. 

Instead, it utilizes $O(N)$ time-complexity algorithms relying on **Nested Dictionaries**. By mapping data into structural "Filing Cabinets" (e.g., `Dictionary<string, Dictionary<string, long>>`), the application can calculate complex aggregations like nested Min/Max/Averages and historical timeline sorting in a single pass of the dataset.

## 🛠️ Tech Stack

* **Framework:** .NET Core / .NET 6+ (Web API)
* **Language:** C#
* **Documentation:** Swagger / OpenAPI

## 💻 Getting Started

### Prerequisites
* [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.
* An IDE like Visual Studio, VS Code, or Rider.

### Installation & Running
1. Clone the repository:
   ```bash
   git clone [https://github.com/your-username/IceCreamShopSales.git](https://github.com/your-username/IceCreamShopSales.git)