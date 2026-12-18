using MySqlConnector;

namespace PGMS_Data
{
    public class SalesDataService
    {
        // "to" is exclusive: the Logic layer passes the day AFTER the last day wanted,
        // so an order at 11:59 PM on the last day is still included.
        public List<SalesRecord> RetrieveOrders(DateTime from, DateTime to)
        {
            var results = new List<SalesRecord>();

            const string sql = @"SELECT o.OrderID, o.OrderDate, u.Username,
                                        SUM(oi.Quantity) AS ItemCount, o.TotalAmount
                                 FROM Orders o
                                 INNER JOIN Users u ON u.UserID = o.UserID
                                 INNER JOIN OrderItems oi ON oi.OrderID = o.OrderID
                                 WHERE o.OrderDate >= @From AND o.OrderDate < @To
                                 GROUP BY o.OrderID, o.OrderDate, u.Username, o.TotalAmount
                                 ORDER BY o.OrderDate DESC;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@From", MySqlDbType.DateTime).Value = from;
            cmd.Parameters.Add("@To", MySqlDbType.DateTime).Value = to;
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new SalesRecord
                {
                    OrderID = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    Username = reader.GetString(2),
                    ItemCount = Convert.ToInt32(reader.GetValue(3)), // SUM() isn't a plain int
                    TotalAmount = reader.GetDecimal(4)
                });
            }

            return results;
        }

        // Best sellers: units and revenue per product, biggest revenue first.
        public List<ProductSales> RetrieveProductSales(DateTime from, DateTime to)
        {
            var results = new List<ProductSales>();

            const string sql = @"SELECT p.ProductName,
                                        SUM(oi.Quantity) AS UnitsSold,
                                        SUM(oi.Quantity * oi.UnitPrice) AS Revenue
                                 FROM OrderItems oi
                                 INNER JOIN Orders o ON o.OrderID = oi.OrderID
                                 INNER JOIN Products p ON p.ProductID = oi.ProductID
                                 WHERE o.OrderDate >= @From AND o.OrderDate < @To
                                 GROUP BY p.ProductID, p.ProductName
                                 ORDER BY Revenue DESC;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@From", MySqlDbType.DateTime).Value = from;
            cmd.Parameters.Add("@To", MySqlDbType.DateTime).Value = to;
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new ProductSales
                {
                    ProductName = reader.GetString(0),
                    UnitsSold = Convert.ToInt32(reader.GetValue(1)),
                    Revenue = Convert.ToDecimal(reader.GetValue(2))
                });
            }

            return results;
        }
    }
}