using hadiMamaAl.Business.Operations.Detail.Dtos;
using hadiMamaAl.Business.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.Operations.Detail
{
    public interface IDetailService
    {

        Task<ServiceMessage> AddDetail(AddDetailDto detail);


    }
}
