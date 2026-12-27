using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApontamentoAPI.Models
{
    public class ProductEntity
    {
        public string ProductCode {get; set;} = string.Empty;
        public string ProductDescription {get; set;} = string.Empty;
        public string Image {get; set;} = string.Empty;
        public decimal CycleTime {get; set;} = 0;
        public List<ProductMaterialEntity> ProductMaterials {get; set;} = new();
    }
}