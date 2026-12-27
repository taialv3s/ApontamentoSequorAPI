using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApontamentoAPI.Models
{
    public class ProductionEntity
    {
        public long Id { get; set; }    
        public string Email { get; set; } = string.Empty;
        public string Order { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Quantity { get; set; }
        public string MaterialCode { get; set; } = string.Empty;
        public decimal CycleTime { get; set; }

        public UserEntity? User { get; set; }
        public OrderEntity? OrderEntity { get; set; }
        public MaterialEntity? Material { get; set; }
    }
}