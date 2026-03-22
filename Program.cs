using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Repositories;

namespace WarehouseManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var productRepo = new ProductRepository();
            var supplierRepo = new SupplierRepository();
            var customerRepo = new CustomerRepository();

            supplierRepo.Add(new Supplier(1, "ТОВ Металопостач", "+380501234567", "metal@ukr.net"));
            supplierRepo.Add(new Supplier(2, "ФОП Іваненко", "+380671234567", "ivanen@gmail.com"));

            customerRepo.Add(new Customer(1, "Будмаркет", "+380631234567", "bud@ukr.net"));
            customerRepo.Add(new Customer(2, "АТБ Сервіс", "+380951234567", "atb@ukr.net"));

            var p1 = new Product(1, "Цвяхи 100мм", "NL-100", 1, "кг", 10m, 45m);
            p1.Quantity = 3;
            var p2 = new Product(2, "Болти М8", "BM-008", 1, "кг", 5m, 120m);
            p2.Quantity = 20;
            var p3 = new Product(3, "Шурупи 50мм", "SR-050", 1, "кг", 8m, 60m);
            p3.Quantity = 2;

            productRepo.Add(p1);
            productRepo.Add(p2);
            productRepo.Add(p3);

            string result = "";

            result = "=== Всі товари ===\n";
            List<Product> all = productRepo.GetAll();
            for (int i = 0; i < all.Count; i++)
                result += all[i].ToString() + "\n";
            MessageBox.Show(result, "GetAll");

            result = "=== GetById(2) ===\n";
            Product found = productRepo.GetById(2);
            result += found.ToString();
            MessageBox.Show(result, "GetById");

            result = "=== SearchByName(\"болт\") ===\n";
            List<Product> searched = productRepo.SearchByName("болт");
            for (int i = 0; i < searched.Count; i++)
                result += searched[i].ToString() + "\n";
            MessageBox.Show(result, "SearchByName");

            p2.Quantity = 50;
            productRepo.Update(p2);
            result = "=== Після Update Болтів (Quantity = 50) ===\n";
            result += productRepo.GetById(2).ToString();
            MessageBox.Show(result, "Update");

            result = "=== Товари з малим залишком ===\n";
            List<Product> lowStock = productRepo.GetLowStock();
            for (int i = 0; i < lowStock.Count; i++)
                result += lowStock[i].ToString() + "\n";
            MessageBox.Show(result, "GetLowStock");

            productRepo.Delete(3);
            result = "=== Після Delete(3) - Шурупи видалено ===\n";
            List<Product> afterDelete = productRepo.GetAll();
            for (int i = 0; i < afterDelete.Count; i++)
                result += afterDelete[i].ToString() + "\n";
            MessageBox.Show(result, "Delete");

            result = "=== Всі постачальники ===\n";
            List<Supplier> suppliers = supplierRepo.GetAll();
            for (int i = 0; i < suppliers.Count; i++)
                result += $"{suppliers[i].Name} - {suppliers[i].Phone}\n";
            MessageBox.Show(result, "Suppliers");

            result = "=== Всі покупці ===\n";
            List<Customer> customers = customerRepo.GetAll();
            for (int i = 0; i < customers.Count; i++)
                result += $"{customers[i].Name} - {customers[i].Phone}\n";
            MessageBox.Show(result, "Customers");

            //Application.Run(new Forms.MainForm());
        }
    }
}