using System;

namespace PMS
{
    internal static class OfferPricing
    {
        public static decimal Calculate(decimal price, decimal? percent)
        {
            if (price < 0) throw new ArgumentOutOfRangeException("price");
            if (!percent.HasValue || percent.Value <= 0 || percent.Value >= 100) return price;
            return Math.Round(price * (100 - percent.Value) / 100, 2, MidpointRounding.AwayFromZero);
        }
    }

    internal sealed class OfferPriceCalculator : IPriceCalculator
    {
        public decimal CalculateUnitPrice(decimal price, decimal? discountPercent)
        {
            return OfferPricing.Calculate(price, discountPercent);
        }
    }
}
