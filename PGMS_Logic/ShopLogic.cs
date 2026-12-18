using PGMS_Data;

namespace PGMS_Logic
{
    // One row in the cart. LineTotal is calculated, so it can't go out of sync.
    public record CartLine(int ProductID, string ProductName, decimal UnitPrice, int Quantity)
    {
        public decimal LineTotal => UnitPrice * Quantity;
    }

    public class ShopLogic
    {
        public const int MaxPerLine = 99;

        private readonly ShopDataService _dataService = new ShopDataService();

        // Latest product list from SQL, used to check stock while the customer shops.
        private List<Product> _products = new List<Product>();

        private readonly List<CartLine> _cart = new List<CartLine>();

        // ---------- Products ----------

        // Call when the form opens, and after checkout to refresh stock.
        public (bool Success, string Message) LoadProducts()
        {
            try
            {
                _products = _dataService.RetrieveAllProducts();
                return (true, string.Empty);
            }
            catch (Exception)
            {
                return (false, "Could not load the products. Please try again later.");
            }
        }

        public IReadOnlyList<Product> GetProducts()
        {
            return _products.ToList();
        }

        // ---------- Cart ----------

        public IReadOnlyList<CartLine> GetCart()
        {
            return _cart.ToList(); // a copy, so the Form can't change the cart directly
        }

        public decimal GetTotal()
        {
            return Math.Round(_cart.Sum(line => line.LineTotal), 2);
        }

        // Adds to whatever is already in the cart for that product.
        public (bool Success, string Message) AddToCart(int productId, int quantity)
        {
            if (quantity < 1)
                return (false, "Quantity must be at least 1.");

            int alreadyInCart = _cart.FirstOrDefault(l => l.ProductID == productId)?.Quantity ?? 0;
            return SetLine(productId, alreadyInCart + quantity);
        }

        // Replaces the quantity. Zero or less removes the line.
        public (bool Success, string Message) SetQuantity(int productId, int quantity)
        {
            if (quantity <= 0)
            {
                RemoveFromCart(productId);
                return (true, "Item removed from your cart.");
            }

            return SetLine(productId, quantity);
        }

        public void RemoveFromCart(int productId)
        {
            _cart.RemoveAll(l => l.ProductID == productId);
        }

        public void ClearCart()
        {
            _cart.Clear();
        }

        // The one place that checks quantity rules, so Add and Set can't disagree.
        private (bool Success, string Message) SetLine(int productId, int newQuantity)
        {
            Product? product = _products.FirstOrDefault(p => p.ProductID == productId);
            if (product == null)
                return (false, "That product is no longer available.");

            if (newQuantity > MaxPerLine)
                return (false, $"You can buy at most {MaxPerLine} of one item.");

            if (newQuantity > product.Stock)
            {
                return (false, product.Stock == 0
                    ? $"{product.ProductName} is out of stock."
                    : $"Only {product.Stock} of {product.ProductName} left in stock.");
            }

            var line = new CartLine(product.ProductID, product.ProductName, product.Price, newQuantity);

            int index = _cart.FindIndex(l => l.ProductID == productId);
            if (index >= 0)
                _cart[index] = line;
            else
                _cart.Add(line);

            return (true, string.Empty);
        }

        // ---------- Checkout ----------

        public (bool Success, string Message) Checkout(int userId)
        {
            if (_cart.Count == 0)
                return (false, "Your cart is empty.");

            try
            {
                // 1. Re-read stock and prices; they may have changed since the form opened.
                _products = _dataService.RetrieveAllProducts();

                var order = new Order
                {
                    UserID = userId,
                    OrderDate = DateTime.Now
                };

                bool priceChanged = false;

                for (int i = 0; i < _cart.Count; i++)
                {
                    CartLine line = _cart[i];
                    Product? product = _products.FirstOrDefault(p => p.ProductID == line.ProductID);

                    if (product == null)
                        return (false, $"{line.ProductName} is no longer available. Please remove it from your cart.");

                    if (line.Quantity > product.Stock)
                    {
                        return (false, product.Stock == 0
                            ? $"{product.ProductName} just went out of stock. Please remove it from your cart."
                            : $"Only {product.Stock} of {product.ProductName} left. Please lower the quantity.");
                    }

                    if (line.UnitPrice != product.Price)
                    {
                        // Keep the cart in step with the real price.
                        _cart[i] = line with { UnitPrice = product.Price };
                        priceChanged = true;
                    }

                    order.Items.Add(new OrderItem
                    {
                        ProductID = product.ProductID,
                        Quantity = line.Quantity,
                        UnitPrice = product.Price
                    });
                }

                // 2. A changed price needs the customer's OK before charging them.
                if (priceChanged)
                    return (false, "Some prices have changed. Please review your cart total and check out again.");

                order.TotalAmount = Math.Round(order.Items.Sum(i => i.UnitPrice * i.Quantity), 2);

                // 3. Save the order and deduct stock in one transaction.
                OrderOutcome outcome = _dataService.PlaceOrder(order);

                switch (outcome)
                {
                    case OrderOutcome.Placed:
                        ClearCart();
                        LoadProducts(); // show the new stock levels
                        return (true, $"Order placed. Total: ₱{order.TotalAmount:N2}");

                    case OrderOutcome.OutOfStock:
                        LoadProducts();
                        return (false, "Someone else just bought some of these items. Please review your cart.");

                    default:
                        return (false, "Something went wrong while placing your order.");
                }
            }
            catch (Exception)
            {
                return (false, "Could not connect to the database. Please try again later.");
            }
        }
    }
}