using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace PMS
{
    internal sealed class OrderSummary
    {
        private readonly ReadOnlyCollection<OrderItem> items;
        public ReadOnlyCollection<OrderItem> Items { get { return items; } }
        public decimal Total { get; private set; }

        public OrderSummary(IEnumerable<OrderItem> orderItems)
        {
            if (orderItems == null) throw new ArgumentNullException("orderItems");
            var copy = new List<OrderItem>();
            decimal total = 0;
            foreach (OrderItem item in orderItems)
            {
                if (item == null) throw new ArgumentException("Order items cannot be null.", "orderItems");
                copy.Add(item);
                total += item.LineTotal;
            }
            items = copy.AsReadOnly();
            Total = total;
        }
    }
}
