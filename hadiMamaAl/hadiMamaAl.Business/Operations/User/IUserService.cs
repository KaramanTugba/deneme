using hadiMamaAl.Business.Operations.User.Dtos;
using hadiMamaAl.Business.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.Operations.User
{
    public interface IUserService
    {
    Task<ServiceMessage> AddUser(AddUserDto user);
        //async bcause unitofwork


        ServiceMessage<UserInfoDto> LoginUser(LoginUserDto user);


    }
}
