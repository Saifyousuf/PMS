using System;
using System.Text.RegularExpressions;

namespace PMS
{
    internal static class CatalogSizeDisplay
    {
        private static readonly Regex Measurement = new Regex(
            @"\b\d+(?:\.\d+)?\s*(?:mcg|mg|ml|gm|g|iu)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static string Describe(string name, string packSize)
        {
            if (!String.IsNullOrWhiteSpace(packSize)) return "Pack: " + packSize.Trim();
            var match = Measurement.Match(name ?? "");
            return match.Success ? "Strength / volume: " + match.Value.Trim() : "Pack size not set";
        }
    }
}
