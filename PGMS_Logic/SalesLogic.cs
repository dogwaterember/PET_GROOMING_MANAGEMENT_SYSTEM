using PGMS_Data;

namespace PGMS_Logic
{
    // Everything the Sales form shows, bundled into one result.
    public class SalesReport
    {
        public List<SalesRecord> Orders { get; set; } = new List<SalesRecord>();
        public List<ProductSales> ProductSales { get; set; } = new List<ProductSales>();
        public int OrderCount => Orders.Count;
        public decimal TotalRevenue { get; set; }
        public int TotalUnits { get; set; }
        public decimal AverageOrder => OrderCount == 0 ? 0m : Math.Round(TotalRevenue / OrderCount, 2);
        public string? BestSeller => ProductSales.FirstOrDefault()?.ProductName;
    }

    public class SalesLogic
    {
        private readonly SalesDataService _dataService = new SalesDataService();

        // ---------- Quick periods ----------

        public const string PeriodToday = "Today";
        public const string PeriodThisWeek = "This Week";
        public const string PeriodThisMonth = "This Month";
        public const string PeriodAllTime = "All Time";
        public const string PeriodCustom = "Custom Range";

        // Feeds the period dropdown, so the Form never hardcodes the names.
        public IReadOnlyList<string> GetPeriodOptions()
        {
            return new[] { PeriodToday, PeriodThisWeek, PeriodThisMonth, PeriodAllTime, PeriodCustom };
        }

        // Turns a period name into first and last day (both inclusive).
        // For Custom Range, the Form's own date pickers are used instead.
        public (DateTime From, DateTime To) GetPeriodDates(string period)
        {
            DateTime today = DateTime.Today;

            switch (period)
            {
                case PeriodToday:
                    return (today, today);

                case PeriodThisWeek:
                    // Weeks start on Monday.
                    int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
                    DateTime monday = today.AddDays(-daysSinceMonday);
                    return (monday, today);

                case PeriodThisMonth:
                    return (new DateTime(today.Year, today.Month, 1), today);

                case PeriodAllTime:
                    return (new DateTime(2000, 1, 1), today);

                default:
                    return (today, today);
            }
        }

        // ---------- Validation ----------

        public (bool IsValid, string Message) ValidateRange(DateTime from, DateTime to)
        {
            if (from.Date > to.Date)
                return (false, "The start date cannot be after the end date.");

            if (from.Date > DateTime.Today)
                return (false, "The start date cannot be in the future.");

            return (true, string.Empty);
        }

        // ---------- Report ----------

        // from and to are whole days, both inclusive. The extra day is added here
        // because the Data layer's "to" is exclusive (see SalesDataService).
        public (bool Success, string Message, SalesReport Report) GetReport(DateTime from, DateTime to)
        {
            var check = ValidateRange(from, to);
            if (!check.IsValid)
                return (false, check.Message, new SalesReport());

            try
            {
                DateTime start = from.Date;
                DateTime endExclusive = to.Date.AddDays(1);

                var report = new SalesReport
                {
                    Orders = _dataService.RetrieveOrders(start, endExclusive),
                    ProductSales = _dataService.RetrieveProductSales(start, endExclusive)
                };

                report.TotalRevenue = Math.Round(report.Orders.Sum(o => o.TotalAmount), 2);
                report.TotalUnits = report.ProductSales.Sum(p => p.UnitsSold);

                return (true, string.Empty, report);
            }
            catch (Exception)
            {
                return (false, "Could not load the sales report from the database.", new SalesReport());
            }
        }
    }
}