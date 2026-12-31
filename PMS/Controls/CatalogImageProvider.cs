using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;

namespace PMS
{
    internal sealed class CatalogImageProvider : IDisposable
    {
        private readonly Dictionary<string, Image> cache = new Dictionary<string, Image>();

        public Image Get(string imageKey)
        {
            if (String.IsNullOrWhiteSpace(imageKey)) return null;
            string key = Path.GetFileNameWithoutExtension(imageKey);
            Image image;
            if (cache.TryGetValue(key, out image)) return image;
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Products", key + ".jpg");
            if (!File.Exists(path)) return null;
            try
            {
                using (var source = Image.FromFile(path)) image = new Bitmap(source);
            }
            catch (Exception error) when (error is IOException || error is ArgumentException || error is ExternalException)
            {
                return null;
            }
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
