using System;

namespace PMS
{
    internal sealed class OrderItem
    {
        public string ProductName { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }
        public decimal LineTotal { get { return UnitPrice * Quantity; } }

        public OrderItem(string productName, decimal unitPrice) : this(productName, unitPrice, 1) { }

        public OrderItem(string productName, decimal unitPrice, int quantity)
        {
            if (String.IsNullOrWhiteSpace(productName)) throw new ArgumentException("Product name is required.", "productName");
            if (unitPrice < 0) throw new ArgumentOutOfRangeException("unitPrice");
            if (quantity <= 0) throw new ArgumentOutOfRangeException("quantity");
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
