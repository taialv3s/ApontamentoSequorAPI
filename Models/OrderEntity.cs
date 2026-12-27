using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApontamentoAPI.Models
{
    public class OrderEntity
    {
        public string Order {get; set;} = string.Empty;
        public decimal Quantity {get; set;} = 0;
        public string ProductCode {get; set;} = string.Empty;
        public ProductEntity Product {get; set;} = new ProductEntity();
    }

}