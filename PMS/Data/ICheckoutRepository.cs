namespace PMS
{
    internal interface ICheckoutRepository
    {
        CheckoutReceipt PlaceOrder(string username);
    }
}
