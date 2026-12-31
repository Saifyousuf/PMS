namespace PMS
{
    internal sealed class StockItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Quantity { get; set; }
        public int ReorderLevel { get; set; }

        public bool Low { get { return Quantity.HasValue && Quantity.Value > 0 && Quantity.Value <= ReorderLevel; } }
        public bool Out { get { return Quantity.HasValue && Quantity.Value == 0; } }
        public string Status { get { return !Quantity.HasValue ? "Not set" : Out ? "Out of stock" : Low ? "Low stock" : "In stock"; } }
    }

}
