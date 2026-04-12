using System.Text.Json.Serialization;

namespace WarehouseManagementSystem.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        [JsonConstructor]
        public Supplier() { }

        public Supplier(int id, string name, string phone, string email, string address = "")
        {
            Id = id;
            Name = name;
            Phone = phone;
            Email = email;
            Address = address;
        }
    }
}