using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Data.Entities
{

        public class OrderEntity : BaseEntity
        {
            public DateTime OrderDate { get; set; } = DateTime.UtcNow;
            public int TotalAmount { get; set; }
            public int CustomerId { get; set; }

            public UserEntity User { get; set; }
            public ICollection<OrderProductEntity> OrderProducts { get; set; }
        }

        public class OrderConfiguration : BaseConfiguration<OrderEntity>
        {
            public override void Configure(EntityTypeBuilder<OrderEntity> builder)
            {
                base.Configure(builder);
                builder.Property(o => o.OrderDate).IsRequired();
            }
        }
    }