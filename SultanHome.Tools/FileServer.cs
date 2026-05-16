using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SultanHome.Tools
{
    public static class FileServer
    {
        public static string GetProductFilePath(int productId)
        {
            if (Directory.Exists(Path.Combine("Files", "Products", productId.ToString())))
            {
                string[] files = Directory.GetFiles(Path.Combine("Files", "Products", productId.ToString()));

                foreach (string file in files)
                {
                    if (!file.Contains("desktop.ini"))
                        return file;
                }
            }

            return string.Empty;
        }

        public static byte[]? GetProductFileByByteArray(int productId)
        {
            string path = Path.Combine("Files", "Products", productId.ToString());
            if (Directory.Exists(path))
            {
                string[] files = Directory.GetFiles(path);

                foreach (string file in files)
                {
                    if (!file.Contains("desktop.ini"))
                        return File.ReadAllBytes(file);
                }
            }

            return null;
        }

        public static void SaveProductFile(int productId, string name, string image)
        {
            if (!Directory.Exists("Files/Products/" + productId))
            {
                Directory.CreateDirectory("Files/Products/" + productId);
            }

            string fileName = name.Replace(" ", "_") + ".jpeg";

            File.Copy(image, Path.Combine("Files", "Products", productId.ToString(), fileName));
        }

        public static void SaveProductFile(int productId, string name, byte[] image)
        {
            if (!Directory.Exists("Files/Products/" + productId))
            {
                Directory.CreateDirectory("Files/Products/" + productId);
            }

            string fileName = name.Replace(" ", "_") + ".jpeg";

            MemoryStream ms = new MemoryStream(image);
            File.WriteAllBytes(Path.Combine("Files", "Products", productId.ToString(), fileName), image);
        }
    }
}
