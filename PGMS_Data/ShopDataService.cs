using MySqlConnector;

namespace PGMS_Data
{
    public class ShopDataService
    {
        // Feeds the shop's product list.
        public List<Product> RetrieveAllProducts()
        {
            var results = new List<Product>();

            const string sql = @"SELECT ProductID, ProductName, Price, Stock
                                 FROM Products
                                 ORDER BY ProductName;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new Product
                {
                    ProductID = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    Stock = reader.GetInt32(3)
                });
            }

            return results;
        }

        // Saves the order and deducts stock as ONE transaction:
        // either everything happens or nothing does.
        public OrderOutcome PlaceOrder(Order order)
        {
            if (order == null || order.Items.Count == 0)
                return OrderOutcome.Error;

            try
            {
                using var conn = new MySqlConnection(DbConfig.ConnectionString);
                conn.Open();
                using var tx = conn.BeginTransaction();

                // 1. The order header
                const string orderSql = @"INSERT INTO Orders (UserID, OrderDate, TotalAmount)
                                          VALUES (@UserID, @OrderDate, @Total);";

                long orderId;
                using (var cmd = new MySqlCommand(orderSql, conn, tx))
                {
                    cmd.Parameters.Add("@UserID", MySqlDbType.Int32).Value = order.UserID;
                    cmd.Parameters.Add("@OrderDate", MySqlDbType.DateTime).Value = order.OrderDate;
                    cmd.Parameters.Add("@Total", MySqlDbType.NewDecimal).Value = order.TotalAmount;
                    cmd.ExecuteNonQuery();
                    orderId = cmd.LastInsertedId;
                }

                // 2. Each line: deduct stock (guarded), then record the line
                const string stockSql = @"UPDATE Products
                                          SET Stock = Stock - @Qty
                                          WHERE ProductID = @Id AND Stock >= @Qty;";

                const string itemSql = @"INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice)
                                         VALUES (@OrderID, @ProductID, @Qty, @UnitPrice);";

                foreach (OrderItem item in order.Items)
                {
                    using (var stockCmd = new MySqlCommand(stockSql, conn, tx))
                    {
                        stockCmd.Parameters.Add("@Qty", MySqlDbType.Int32).Value = item.Quantity;
                        stockCmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = item.ProductID;

                        // 0 rows changed means there wasn't enough stock left.
                        if (stockCmd.ExecuteNonQuery() != 1)
                        {
                            tx.Rollback();
                            return OrderOutcome.OutOfStock;
                        }
                    }

                    using (var itemCmd = new MySqlCommand(itemSql, conn, tx))
                    {
                        itemCmd.Parameters.Add("@OrderID", MySqlDbType.Int32).Value = (int)orderId;
                        itemCmd.Parameters.Add("@ProductID", MySqlDbType.Int32).Value = item.ProductID;
                        itemCmd.Parameters.Add("@Qty", MySqlDbType.Int32).Value = item.Quantity;
                        itemCmd.Parameters.Add("@UnitPrice", MySqlDbType.NewDecimal).Value = item.UnitPrice;
                        itemCmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return OrderOutcome.Placed;
            }
            catch (MySqlException)
            {
                // An uncommitted transaction rolls back automatically when disposed.
                return OrderOutcome.Error;
            }
        }
    }
}