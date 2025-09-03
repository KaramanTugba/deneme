using hadiMamaAl.Data.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Data.Entities
{
    public class DetailEntity :BaseEntity
    {
        public string Age { get; set; }
        public int Sterile { get; set; }
        public Type_A type_a { get; set; }

        public ICollection<ProductDetailEntity> ProductDetail { get; set; }
    }

    public class DetailConfiguration : BaseConfiguration<DetailEntity>
    {
        public override void Configure(EntityTypeBuilder<DetailEntity> builder)
        {
            base.Configure(builder);
        }
    }





}
