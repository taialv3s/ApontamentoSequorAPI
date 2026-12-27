using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApontamentoAPI.Models
{
    public class ProductMaterialEntity
    {
        public string ProductCode { get; set; } = string.Empty;
        public ProductEntity Product { get; set; } = null!;
        public string MaterialCode { get; set; } = string.Empty;
        public MaterialEntity Material { get; set; } = null!;
    }
}