using hadiMamaAl.Business.DataProtection;
using hadiMamaAl.Business.Operations.User.Dtos;
using hadiMamaAl.Business.Types;
using hadiMamaAl.Data.Entities;
using hadiMamaAl.Data.Enums;
using hadiMamaAl.Data.Repositories;
using hadiMamaAl.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.Operations.User
{
    public class UserManager : IUserService
    {

        private readonly IUnitOfWork _unit;
        private readonly IRepository<UserEntity> _userRepo;
        private readonly IDataProtection _protector;

        public UserManager(IUnitOfWork unit, IRepository<UserEntity> userRepo , IDataProtection protector)
        {
            _unit = unit;
            _userRepo = userRepo;
            _protector = protector;
        }


        public async Task<ServiceMessage> AddUser(AddUserDto user)
        {
            var hasMail = _userRepo.GetAll(x =>x.Email.ToLower() ==user.Email.ToLower());

            if (hasMail.Any())
            {
                return new ServiceMessage
                {
                    IsSucceed = false,
                    Message = "Mail adresi kullanılıyor."
                };
            }
                var userEntity = new UserEntity()
                {
                    Email = user.Email,
                    Password = _protector.Protect(user.Password),
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    BirthDate = user.BirthDate,
                    Role=Role.User
                };

                _userRepo.Add(userEntity);

                try
                {
                    await _unit.SaveChangesAsync();
                }
                catch (Exception)
                {

                    throw new Exception("Kullanıcı kaydı yapılamadı");
                }


                return new ServiceMessage
                {

                    IsSucceed = true
                };





        }

        public ServiceMessage<UserInfoDto> LoginUser(LoginUserDto user)
        {
            var userEntity = _userRepo.Get(x => x.Email.ToLower() == user.Email.ToLower());

            if (userEntity == null)
            {
                return new ServiceMessage<UserInfoDto>
                {
                    IsSucceed = false,
                    Message = "Kullanıcı adı veya şifre hatalı."


                };
               
}
            var unprotectedPassword = _protector.UnProtect(userEntity.Password);

            if(unprotectedPassword == user.Password)
            {
                return new ServiceMessage<UserInfoDto>
                {

                    IsSucceed = true,

                    Data = new UserInfoDto
                    {
                        Email = userEntity.Email,
                        FirstName = userEntity.FirstName,
                        LastName = userEntity.LastName,
                        Role= userEntity.Role,
                    }
                };


            }
            else
            {
                return new ServiceMessage<UserInfoDto>
                {
                    IsSucceed = false,
                    Message = "Kullanıcı adı veya şifre hatalı."

                };

            }

        }
    }

}
