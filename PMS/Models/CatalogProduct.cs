namespace PMS
{
    internal sealed class CatalogProduct
    {
        public int Id;
        public string Name, Category, ImageKey, PackSize;
        public decimal Price;
        public decimal? Discount;
        public decimal SalePrice { get { return OfferPricing.Calculate(Price, Discount); } }
    }
}
