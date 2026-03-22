using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories
{
    public class CustomerRepository : IRepository<Customer>
    {
        private List<Customer> _customers = new List<Customer>();

        public List<Customer> GetAll()
        {
            return _customers;
        }

        public Customer GetById(int id)
        {
            for (int i = 0; i < _customers.Count; i++)
            {
                if (_customers[i].Id == id)
                    return _customers[i];
            }
            return null;
        }

        public void Add(Customer item)
        {
            for (int i = 0; i < _customers.Count; i++)
            {
                if (_customers[i].Id == item.Id)
                    throw new Exception($"Покупець з Id {item.Id} вже існує.");
            }
            _customers.Add(item);
        }

        public void Update(Customer item)
        {
            for (int i = 0; i < _customers.Count; i++)
            {
                if (_customers[i].Id == item.Id)
                {
                    _customers[i] = item;
                    return;
                }
            }
            throw new Exception($"Покупець з Id {item.Id} не знайдено.");
        }

        public void Delete(int id)
        {
            for (int i = 0; i < _customers.Count; i++)
            {
                if (_customers[i].Id == id)
                {
                    _customers.RemoveAt(i);
                    return;
                }
            }
            throw new Exception($"Покупець з Id {id} не знайдено.");
        }
    }
}