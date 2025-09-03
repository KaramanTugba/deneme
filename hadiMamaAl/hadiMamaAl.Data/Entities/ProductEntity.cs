using hadiMamaAl.Data.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Data.Entities
{
    public class ProductEntity : BaseEntity
    {
        ////  public int ProductId { get; set; }
        //  public string ProductName { get; set; }
        //  public decimal Price { get; set; }
        //  public int StockQuantity { get; set; }

        //public int Id { get; set; }
        public string ProductName { get; set; }
        public int Price { get; set; }
        public int StockQuantity { get; set; }
        public FoodType FoodTypeType { get; set; } 
        public Brand Brand { get; set; }



        public ICollection<OrderProductEntity> OrderProducts { get; set; }
        public ICollection<OrderEntity> Order { get; set; }
        public ICollection<ProductDetailEntity> ProductDetail { get; set; }


    }
    public class ProductConfiguration : BaseConfiguration<ProductEntity>
    {
        public override void Configure(EntityTypeBuilder<ProductEntity> builder)
        {
            base.Configure(builder);
        }
    }

}
