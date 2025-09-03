using hadiMamaAl.Business.Operations.Detail.Dtos;
using hadiMamaAl.Business.Types;
using hadiMamaAl.Data.Entities;
using hadiMamaAl.Data.Repositories;
using hadiMamaAl.Data.UnitOfWork;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.Operations.Detail
{

    public class DetailManager : IDetailService
    {
        private readonly IUnitOfWork _unitof;
        private readonly IRepository<DetailEntity> _repo;


        public DetailManager ( IUnitOfWork unit, IRepository<DetailEntity> repo )
        {
            _unitof = unit;
            _repo = repo;

        }

        public async Task<ServiceMessage> AddDetail(AddDetailDto detail)
        {
            var hasDetail = _repo.GetAll(x=>x.Age.ToLower()==detail.Age.ToLower()).Any(); 

            if(hasDetail)
            {
                return new ServiceMessage
                {
                    IsSucceed = false,
                    Message = "Detay bulunuyor."
                };

            }

            var detailEntity = new DetailEntity
            {
                Age = detail.Age,
            };

            _repo.Add(detailEntity);

            try
            {
                await _unitof.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw new Exception("Özellik eklenemedi");
            }

            return new ServiceMessage
            {
                IsSucceed = true,
                Message = "Eklendi."
            };



        }
    }
}
