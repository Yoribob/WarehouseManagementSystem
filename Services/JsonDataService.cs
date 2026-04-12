using System.Text.Json;
using System.Text.Json.Serialization;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Services
{
    public static class JsonDataService
    {
        private static readonly string DataFolder = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "data");

        private static readonly string ProductsFile  = Path.Combine(DataFolder, "products.json");
        private static readonly string SuppliersFile = Path.Combine(DataFolder, "suppliers.json");
        private static readonly string CustomersFile = Path.Combine(DataFolder, "customers.json");

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };


        public static void SaveProducts(List<Product> products)
        {
            EnsureDataFolder();
            string json = JsonSerializer.Serialize(products, Options);
            File.WriteAllText(ProductsFile, json);
        }

        public static void SaveSuppliers(List<Supplier> suppliers)
        {
            EnsureDataFolder();
            string json = JsonSerializer.Serialize(suppliers, Options);
            File.WriteAllText(SuppliersFile, json);
        }

        public static void SaveCustomers(List<Customer> customers)
        {
            EnsureDataFolder();
            string json = JsonSerializer.Serialize(customers, Options);
            File.WriteAllText(CustomersFile, json);
        }


        public static List<Product> LoadProducts()
        {
            if (!File.Exists(ProductsFile))
                return new List<Product>();

            string json = File.ReadAllText(ProductsFile);
            return JsonSerializer.Deserialize<List<Product>>(json, Options)
                   ?? new List<Product>();
        }

        public static List<Supplier> LoadSuppliers()
        {
            if (!File.Exists(SuppliersFile))
                return new List<Supplier>();

            string json = File.ReadAllText(SuppliersFile);
            return JsonSerializer.Deserialize<List<Supplier>>(json, Options)
                   ?? new List<Supplier>();
        }

        public static List<Customer> LoadCustomers()
        {
            if (!File.Exists(CustomersFile))
                return new List<Customer>();

            string json = File.ReadAllText(CustomersFile);
            return JsonSerializer.Deserialize<List<Customer>>(json, Options)
                   ?? new List<Customer>();
        }


        private static void EnsureDataFolder()
        {
            if (!Directory.Exists(DataFolder))
                Directory.CreateDirectory(DataFolder);
        }
    }
}