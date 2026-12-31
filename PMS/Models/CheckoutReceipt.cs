using System.Data;

namespace PMS
{
    internal sealed class CheckoutReceipt
    {
        public DataTable Items { get; private set; }
        public decimal Total { get; private set; }

        public CheckoutReceipt(DataTable items, decimal total)
        {
            Items = items;
            Total = total;
        }
    }
}
