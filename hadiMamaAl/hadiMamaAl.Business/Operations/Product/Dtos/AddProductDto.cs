using hadiMamaAl.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.Operations.Product.Dtos
{
    public class AddOrderDto
    {
        public string ProductName { get; set; }
        public int Price { get; set; }
        public int StockQuantity { get; set; }
        public FoodType FoodTypeType { get; set; }
        public Brand Brand { get; set; }



    }
}
