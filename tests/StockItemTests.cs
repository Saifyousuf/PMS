using System;
using PMS;

class StockItemTests
{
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
        Console.WriteLine(passed + " stock, pricing and catalog size tests passed.");
        return 0;
    }
}
