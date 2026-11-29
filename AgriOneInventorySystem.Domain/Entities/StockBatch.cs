using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Entities
{
    public class StockBatch //Stock - Inventory
    {
        public int Id { get; set; }
        public decimal QuantityReceived { get; set; }
        public decimal QuantityRemaining { get; set; }
        public DateTime DateReceived { get; set; }
        public DateTime? ExpirationDate { get; set; } // Nullable para sa non-perishable


        public Product Product { get; set; } = null!;
        public int ProductId { get; set; }

        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    }
}
