using System;

namespace PMS
{
    internal sealed class CatalogProduct
    {
        private readonly IPriceCalculator priceCalculator;
        private decimal price;

        public CatalogProduct() : this(new OfferPriceCalculator()) { }

        public CatalogProduct(IPriceCalculator priceCalculator)
        {
            if (priceCalculator == null) throw new ArgumentNullException("priceCalculator");
            this.priceCalculator = priceCalculator;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string ImageKey { get; set; }
        public string PackSize { get; set; }
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("value");
                price = value;
            }
        }
        public decimal? Discount { get; set; }
        public decimal SalePrice { get { return priceCalculator.CalculateUnitPrice(Price, Discount); } }
    }
}
