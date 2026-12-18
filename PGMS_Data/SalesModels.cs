namespace PGMS_Data
{
    // One row in the sales history grid.
    public class SalesRecord
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Username { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    // One row in the best-sellers grid.
    public class ProductSales
    {
        public string ProductName { get; set; } = string.Empty;
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
    }
}