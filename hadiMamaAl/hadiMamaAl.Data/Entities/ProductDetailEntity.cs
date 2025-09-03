using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Data.Entities
{
    //hangi mam özellik ne
    public class ProductDetailEntity :BaseEntity
    {
        public int ProductId { get; set; }
        public int DetailId { get; set; }


        public ProductEntity Product { get; set; }
        public DetailEntity Detail { get; set; }
    }
    public class ProductDetailConfiguration : BaseConfiguration<ProductDetailEntity>
    {
        public override void Configure(EntityTypeBuilder<ProductDetailEntity> builder)
        {
            base.Configure(builder);
        }
    }


}
