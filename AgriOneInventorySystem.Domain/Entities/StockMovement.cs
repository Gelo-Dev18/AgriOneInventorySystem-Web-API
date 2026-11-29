using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Entities
{
    public class StockMovement
    {
        public int Id { get; set; }
        public required string Type { get; set; }
        public decimal Quantity { get; set; }
        public DateTime? Date { get; set; }
        public string? Notes { get; set; }

        public virtual StockBatch StockBatch { get; set; } = null!;
        public int StockBatchId { get; set; }
        public virtual Product Product { get; set; } = null!;
        public int ProductId { get; set; }
        public virtual Sales? Sales { get; set; }
        public int? ReferenceId { get; set; } //SalesId //Nullable dahil pwedeng walang salesId kapag damage or restock
    }
}
