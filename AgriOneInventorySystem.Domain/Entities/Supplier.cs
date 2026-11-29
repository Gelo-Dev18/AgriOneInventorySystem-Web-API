using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Entities
{
    public class Supplier
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string CompanyName { get; set; }
        public string? Address { get; set; }
        public string? Contact { get; set; }
        public string? Email { get; set; }
        public string? imageFilePath { get; set; }
        //public byte[]? imageFileData { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
