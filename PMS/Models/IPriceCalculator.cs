namespace PMS
{
    internal interface IPriceCalculator
    {
        decimal CalculateUnitPrice(decimal price, decimal? discountPercent);
    }
}
