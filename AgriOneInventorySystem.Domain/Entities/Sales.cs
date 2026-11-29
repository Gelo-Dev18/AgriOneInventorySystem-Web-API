using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Entities
{
    public class Sales
    {
        public int Id { get; set; }
        public decimal QuantitySold { get; set; }
        public decimal PriceAtSaleTime { get; set; }
        public DateTime Date { get; set; }
        //bago

        public decimal TotalAmount { get; set; }
        public virtual Product Product { get; set; } = null!;
        public int ProductId { get; set; }
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    }
}
