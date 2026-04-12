using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Repositories;
using WarehouseManagementSystem.Services;

namespace WarehouseManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var productRepo  = new ProductRepository();
            var supplierRepo = new SupplierRepository();
            var customerRepo = new CustomerRepository();

            foreach (var p in JsonDataService.LoadProducts())
                productRepo.Add(p);

            foreach (var s in JsonDataService.LoadSuppliers())
                supplierRepo.Add(s);

            foreach (var c in JsonDataService.LoadCustomers())
                customerRepo.Add(c);

            if (productRepo.GetAll().Count == 0)
            {
                supplierRepo.Add(new Supplier(1, "ТОВ Металопостач", "+380501234567", "metal@ukr.net"));
                supplierRepo.Add(new Supplier(2, "ФОП Іваненко",     "+380671234567", "ivanen@gmail.com"));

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
            }

            var form = new Forms.MainForm(productRepo, supplierRepo, customerRepo);

            form.FormClosing += (sender, e) =>
            {
                JsonDataService.SaveProducts(productRepo.GetAll());
                JsonDataService.SaveSuppliers(supplierRepo.GetAll());
                JsonDataService.SaveCustomers(customerRepo.GetAll());
            };

            Application.Run(form);
        }
    }
}