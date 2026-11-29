using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public required string ProductName { get; set; }
        public string? imageFilePath { get; set; }
        public byte[]? imageFileData { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DealerPrice { get; set; }
        public decimal SRP { get; set; }
        public int ReorderLevel { get; set; } = 10;
        //bago
        public decimal KgPerSack { get; set; } = 50;
        public decimal PricePerKg { get; set; }


        public virtual Category Category { get; set; } = null!;
        public int CategoryId { get; set; }
        public virtual Supplier Supplier { get; set; } = null!;
        public int SupplierId { get; set; }
        public ICollection<StockBatch> StockBatches { get; set; } = new List<StockBatch>();
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
        public ICollection<Sales> Sales { get; set; } = new List<Sales>();
    }
}
