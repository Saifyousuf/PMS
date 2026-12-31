using System;
using PMS;

class StockItemTests
{
    private sealed class FixedPriceCalculator : IPriceCalculator
    {
        public decimal CalculateUnitPrice(decimal price, decimal? discountPercent) { return 12m; }
    }

    static void ExpectException<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new Exception("Expected " + typeof(T).Name);
    }

    static int Main()
    {
        int passed = 0;
        Action<int?, int, string> check = (quantity, level, expected) =>
        {
            var item = new StockItem { Quantity = quantity, ReorderLevel = level };
            if (item.Status != expected)
                throw new Exception("Expected " + expected + ", received " + item.Status);
            passed++;
        };
        check(null, 5, "Not set");
        check(0, 5, "Out of stock");
        check(1, 5, "Low stock");
        check(5, 5, "Low stock");
        check(6, 5, "In stock");
        check(1, 0, "In stock");
        Action<decimal, decimal?, decimal> priceCheck = (price, discount, expected) =>
        {
            decimal actual = OfferPricing.Calculate(price, discount);
            if (actual != expected) throw new Exception("Expected price " + expected + ", received " + actual);
            passed++;
        };
        priceCheck(100m, 10m, 90m);
        priceCheck(19.99m, 12m, 17.59m);
        priceCheck(0.05m, 10m, 0.05m);
        priceCheck(100m, null, 100m);
        priceCheck(100m, 100m, 100m);
        Action<string, string, string> sizeCheck = (name, pack, expected) =>
        {
            string actual = CatalogSizeDisplay.Describe(name, pack);
            if (actual != expected) throw new Exception("Expected size " + expected + ", received " + actual);
            passed++;
        };
        sizeCheck("ACE 500 MG Tab", null, "Strength / volume: 500 MG");
        sizeCheck("Syrup 100 ML", null, "Strength / volume: 100 ML");
        sizeCheck("Tablet 500 MG", "10 tablets", "Pack: 10 tablets");
        sizeCheck("ACE 500 Tab", null, "Pack size not set");
        sizeCheck("WHISPER MAXI NIGHT 15 pcs Toiletries", null, "Pack: 15 pcs");
        sizeCheck("WRIST SPLINT SIZE: S-M-L-XL-XXL SURGICAL", null, "Available sizes: S-M-L-XL-XXL");
        var product = new CatalogProduct(new FixedPriceCalculator()) { Price = 100m };
        if (product.SalePrice != 12m) throw new Exception("Injected price calculator was not used.");
        passed++;
        ExpectException<ArgumentNullException>(() => new CatalogProduct(null));
        ExpectException<ArgumentOutOfRangeException>(() => product.Price = -1m);
        passed += 2;
        var stock = new StockItem { Quantity = 3, ReorderLevel = 2 };
        if (!stock.CanFulfill(3) || stock.CanFulfill(4)) throw new Exception("Stock fulfillment mismatch.");
        stock.Quantity = null;
        if (stock.CanFulfill(1)) throw new Exception("Unknown stock must not be fulfilled.");
        stock.Quantity = -1;
        if (stock.State != StockState.Invalid || stock.CanFulfill(1)) throw new Exception("Invalid stock state.");
        ExpectException<ArgumentOutOfRangeException>(() => stock.CanFulfill(0));
        passed += 4;
        var summary = new OrderSummary(new[] { new OrderItem("A", 10m, 2), new OrderItem("B", 2.5m) });
        if (summary.Total != 22.5m || summary.Items.Count != 2) throw new Exception("Order total mismatch.");
        passed++;
        ExpectException<ArgumentException>(() => new OrderItem(" ", 1m));
        ExpectException<ArgumentOutOfRangeException>(() => new OrderItem("A", -1m));
        ExpectException<ArgumentOutOfRangeException>(() => new OrderItem("A", 1m, 0));
        ExpectException<ArgumentException>(() => new OrderSummary(new OrderItem[] { null }));
        passed += 4;
        ExpectException<ArgumentOutOfRangeException>(() => OfferPricing.Calculate(-1m, null));
        ExpectException<ArgumentNullException>(() => new OrderSummary(null));
        passed += 2;
        var original = new System.Collections.Generic.List<OrderItem> { new OrderItem("A", 0.1m, 3) };
        var snapshot = new OrderSummary(original);
        original.Clear();
        if (snapshot.Total != 0.3m || snapshot.Items.Count != 1) throw new Exception("Order snapshot changed.");
        passed++;
        stock.Quantity = 1;
        stock.ReorderLevel = -1;
        if (stock.State != StockState.Invalid || stock.CanFulfill(1)) throw new Exception("Invalid reorder level accepted.");
        passed++;
        sizeCheck(null, null, "Pack size not set");
        sizeCheck("Item 20 pcs", "2 packs", "Pack: 2 packs");
        Console.WriteLine(passed + " model checks passed.");
        return 0;
    }
}
