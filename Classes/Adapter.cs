using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace trpo11.Classes
{
    public interface IProductSource
    {
        public List<Product> GetProducts(string filename);
    }
    public class CsvLoaderAdapter : IProductSource
    {
        CsvLoader csvLoader = new();
        public List<Product> GetProducts(string filename)
        {
            return csvLoader.GetProducts(filename);
        }
    }

    public class JsonLoader : IProductSource
    {
        public List<Product> GetProducts(string filename)
        {
            string jsonString = File.ReadAllText(filename);
            List<Product> products = JsonSerializer.Deserialize<List<Product>>(jsonString);

            return products;
        }
    }

    public class CsvLoader
    {
        public List <Product> GetProducts(string filename)
        {
            List<Product> products = new();

            using(StreamReader reader = new StreamReader(filename))
            {
                reader.ReadLine();

                while (!reader.EndOfStream)
                {
                    string[] fields = reader.ReadLine().Split(';');

                    products.Add
                        (new Product 
                        { 
                            Name = fields[0],
                            Price = Convert.ToInt32(fields[1]),
                            Count = Convert.ToInt32(fields[2]),
                        });
                }
            }


            return products;
        }
    }
}
