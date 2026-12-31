using System;
using System.Text.RegularExpressions;

namespace PMS
{
    internal static class CatalogSizeDisplay
    {
        private static readonly Regex Measurement = new Regex(
            @"\b\d+(?:\.\d+)?\s*(?:mcg|mg|ml|gm|g|iu)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex PackCount = new Regex(
            @"\b\d+\s*(?:pcs|pieces|tablets|capsules)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex ListedSize = new Regex(
            @"\bsize\s*:\s*([a-z0-9]+(?:\s*[-/]\s*[a-z0-9]+)*)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static string Describe(string name, string packSize)
        {
            if (!String.IsNullOrWhiteSpace(packSize)) return "Pack: " + packSize.Trim();
            var count = PackCount.Match(name ?? "");
            if (count.Success) return "Pack: " + count.Value.Trim();
            var size = ListedSize.Match(name ?? "");
            if (size.Success) return "Available sizes: " + size.Groups[1].Value.Trim();
            var match = Measurement.Match(name ?? "");
            return match.Success ? "Strength / volume: " + match.Value.Trim() : "Pack size not set";
        }
    }
}
