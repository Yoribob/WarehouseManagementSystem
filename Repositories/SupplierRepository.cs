using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Repositories
{
    public class SupplierRepository : IRepository<Supplier>
    {
        private List<Supplier> _suppliers = new List<Supplier>();

        public List<Supplier> GetAll()
        {
            return _suppliers;
        }

        public Supplier GetById(int id)
        {
            for (int i = 0; i < _suppliers.Count; i++)
            {
                if (_suppliers[i].Id == id)
                    return _suppliers[i];
            }
            return null;
        }

        public void Add(Supplier item)
        {
            for (int i = 0; i < _suppliers.Count; i++)
            {
                if (_suppliers[i].Id == item.Id)
                    throw new Exception($"Постачальник з Id {item.Id} вже існує.");
            }
            _suppliers.Add(item);
        }

        public void Update(Supplier item)
        {
            for (int i = 0; i < _suppliers.Count; i++)
            {
                if (_suppliers[i].Id == item.Id)
                {
                    _suppliers[i] = item;
                    return;
                }
            }
            throw new Exception($"Постачальник з Id {item.Id} не знайдено.");
        }

        public void Delete(int id)
        {
            for (int i = 0; i < _suppliers.Count; i++)
            {
                if (_suppliers[i].Id == id)
                {
                    _suppliers.RemoveAt(i);
                    return;
                }
            }
            throw new Exception($"Постачальник з Id {id} не знайдено.");
        }
    }
}