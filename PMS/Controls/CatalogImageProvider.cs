using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace PMS
{
    internal sealed class CatalogImageProvider : IDisposable
    {
        private readonly Dictionary<string, Image> cache = new Dictionary<string, Image>();

        public Image Get(string imageKey)
        {
            if (String.IsNullOrWhiteSpace(imageKey)) return null;
            string key = Path.GetFileName(imageKey);
            Image image;
            if (cache.TryGetValue(key, out image)) return image;
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Products", key + ".jpg");
            if (!File.Exists(path)) return null;
            using (var source = Image.FromFile(path)) image = new Bitmap(source);
            cache.Add(key, image);
            return image;
        }

        public void Dispose()
        {
            foreach (var image in cache.Values) image.Dispose();
            cache.Clear();
        }
    }
}
