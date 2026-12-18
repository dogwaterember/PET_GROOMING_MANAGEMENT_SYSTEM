using PGMS_Data;

namespace PGMS_Logic
{
    public class InventoryLogic
    {
        // Rules live here as constants so the Forms and the checks share one source.
        public const int LowStockThreshold = 5;
        public const int MaxNameLength = 100;
        public const decimal MaxPrice = 100_000m;
        public const int MaxStock = 100_000;
        public const int MaxRestock = 10_000;

        private readonly ShopDataService _shopData = new ShopDataService();
        private readonly InventoryDataService _inventoryData = new InventoryDataService();

        // ---------- Reading ----------

        // Reuses the shop's product query, so there is only one copy of that SQL.
        public (bool Success, string Message, List<Product> Products) GetAllProducts()
        {
            try
            {
                var list = _shopData.RetrieveAllProducts();
                return (true, string.Empty, list);
            }
            catch (Exception)
            {
                return (false, "Could not load the products from the database.", new List<Product>());
            }
        }

        // The Form uses this to highlight rows. The rule itself stays in this layer.
        public bool IsLowStock(Product product)
        {
            return product.Stock <= LowStockThreshold;
        }

        public int CountLowStock(IEnumerable<Product> products)
        {
            return products.Count(IsLowStock);
        }

        // ---------- Validation ----------

        // Shared by Add and Edit. Stock is checked separately because Edit doesn't change it.
        private (bool IsValid, string Message) ValidateNameAndPrice(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Please enter a product name.");

            if (name.Trim().Length > MaxNameLength)
                return (false, $"Product name must be {MaxNameLength} characters or fewer.");

            if (price <= 0)
                return (false, "Price must be greater than zero.");

            if (price > MaxPrice)
                return (false, $"Price cannot be more than ₱{MaxPrice:N2}.");

            // The database column holds 2 decimal places, so reject anything finer.
            if (decimal.Round(price, 2) != price)
                return (false, "Price can have at most 2 decimal places.");

            return (true, string.Empty);
        }

        public (bool IsValid, string Message) ValidateNewProduct(string name, decimal price, int stock)
        {
            var check = ValidateNameAndPrice(name, price);
            if (!check.IsValid)
                return check;

            if (stock < 0)
                return (false, "Stock cannot be negative.");

            if (stock > MaxStock)
                return (false, $"Starting stock cannot be more than {MaxStock:N0}.");

            return (true, string.Empty);
        }

        // ---------- Add ----------

        public (bool Success, string Message) AddProduct(string name, decimal price, int stock)
        {
            var check = ValidateNewProduct(name, price, stock);
            if (!check.IsValid)
                return (false, check.Message);

            try
            {
                string cleanName = name.Trim();

                if (_inventoryData.DoesProductNameExist(cleanName))
                    return (false, $"A product named \"{cleanName}\" already exists.");

                var product = new Product
                {
                    ProductName = cleanName,
                    Price = price,
                    Stock = stock
                };

                return _inventoryData.AddProduct(product)
                    ? (true, $"\"{cleanName}\" was added to the inventory.")
                    : (false, "Something went wrong while adding the product.");
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }

        // ---------- Edit ----------

        public (bool Success, string Message) UpdateProduct(int productId, string name, decimal price)
        {
            var check = ValidateNameAndPrice(name, price);
            if (!check.IsValid)
                return (false, check.Message);

            try
            {
                string cleanName = name.Trim();

                // excludeId: the product may keep its own name.
                if (_inventoryData.DoesProductNameExist(cleanName, productId))
                    return (false, $"Another product is already named \"{cleanName}\".");

                var product = new Product
                {
                    ProductID = productId,
                    ProductName = cleanName,
                    Price = price
                };

                return _inventoryData.UpdateProduct(product)
                    ? (true, $"\"{cleanName}\" was updated.")
                    : (false, "Something went wrong while updating the product.");
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }

        // ---------- Restock ----------

        public (bool Success, string Message) Restock(Product product, int quantity)
        {
            if (quantity < 1)
                return (false, "Restock quantity must be at least 1.");

            if (quantity > MaxRestock)
                return (false, $"You can restock at most {MaxRestock:N0} units at a time.");

            // The Form's copy of Stock may be a little old, but it is close enough
            // for a ceiling check. The SQL update itself is still safe.
            if ((long)product.Stock + quantity > MaxStock)
                return (false, $"Stock cannot go above {MaxStock:N0}. " +
                               $"{product.ProductName} currently has {product.Stock:N0}.");

            try
            {
                return _inventoryData.AddStock(product.ProductID, quantity)
                    ? (true, $"Added {quantity} to {product.ProductName}.")
                    : (false, "Something went wrong while restocking the product.");
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }

        // ---------- Delete ----------

        public (bool Success, string Message) DeleteProduct(Product product)
        {
            try
            {
                // Sold products are protected so past sales reports stay accurate.
                if (_inventoryData.HasProductBeenSold(product.ProductID))
                {
                    return (false, $"{product.ProductName} has been sold before and cannot be deleted. " +
                                   "Set its stock to zero by leaving it unrestocked instead.");
                }

                return _inventoryData.DeleteProduct(product.ProductID)
                    ? (true, $"\"{product.ProductName}\" was deleted.")
                    : (false, "Something went wrong while deleting the product.");
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }
    }
}