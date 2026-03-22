using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories
{
    public class ProductRepository : IRepository<Product>
    {
        private List<Product> _products = new List<Product>();

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product GetById(int id)
        {
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Id == id)
                    return _products[i];
            }
            return null;
        }

        public void Add(Product item)
        {
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Id == item.Id)
                    throw new Exception($"Товар з Id {item.Id} вже існує.");
            }
            _products.Add(item);
        }

        public void Update(Product item)
        {
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Id == item.Id)
                {
                    _products[i] = item;
                    return;
                }
            }
            throw new Exception($"Товар з Id {item.Id} не знайдено.");
        }

        public void Delete(int id)
        {
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Id == id)
                {
                    _products.RemoveAt(i);
                    return;
                }
            }
            throw new Exception($"Товар з Id {id} не знайдено.");
        }

        public List<Product> SearchByName(string name)
        {
            List<Product> result = new List<Product>();
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Name.ToLower().Contains(name.ToLower()))
                    result.Add(_products[i]);
            }
            return result;
        }

        public List<Product> GetLowStock()
        {
            List<Product> result = new List<Product>();
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].IsLowStock())
                    result.Add(_products[i]);
            }
            return result;
        }
    }
}