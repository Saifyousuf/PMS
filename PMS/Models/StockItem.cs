using System;

namespace PMS
{
    internal enum StockState
    {
        NotSet,
        OutOfStock,
        LowStock,
        InStock,
        Invalid
    }

    internal sealed class StockItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Quantity { get; set; }
        public int ReorderLevel { get; set; }

        public StockState State
        {
            get
            {
                if (!Quantity.HasValue) return StockState.NotSet;
                if (Quantity.Value < 0 || ReorderLevel < 0) return StockState.Invalid;
                if (Quantity.Value == 0) return StockState.OutOfStock;
                return Quantity.Value <= ReorderLevel ? StockState.LowStock : StockState.InStock;
            }
        }

        public bool Low { get { return State == StockState.LowStock; } }
        public bool Out { get { return State == StockState.OutOfStock; } }
        public string Status
        {
            get
            {
                switch (State)
                {
                    case StockState.NotSet: return "Not set";
                    case StockState.OutOfStock: return "Out of stock";
                    case StockState.LowStock: return "Low stock";
                    case StockState.InStock: return "In stock";
                    default: return "Invalid stock";
                }
            }
        }

        public bool CanFulfill(int requestedQuantity)
        {
            if (requestedQuantity <= 0) throw new ArgumentOutOfRangeException("requestedQuantity");
            return State != StockState.Invalid && Quantity.HasValue && Quantity.Value >= requestedQuantity;
        }
    }

}
