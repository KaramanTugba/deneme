using hadiMamaAl.Business.Operations.Detail.Dtos;
using hadiMamaAl.Business.Operations.Product.Dtos;
using hadiMamaAl.Business.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.Operations.Product
{
    public interface IProductService
    {
        Task<ServiceMessage> AddProduct (AddOrderDto product);
        Task<ServiceMessage>DeleteProduct (int id);
    }
}
