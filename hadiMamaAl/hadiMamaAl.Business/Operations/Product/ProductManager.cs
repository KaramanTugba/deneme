using hadiMamaAl.Business.Operations.Product.Dtos;
using hadiMamaAl.Business.Types;
using hadiMamaAl.Data.Entities;
using hadiMamaAl.Data.Repositories;
using hadiMamaAl.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hadiMamaAl.Business.Operations.Product
{
    public class ProductManager : IProductService
    {
        private readonly IUnitOfWork _unitof;
        private readonly IRepository<ProductEntity> _repo;

        public ProductManager(IUnitOfWork unit, IRepository<ProductEntity> repo)
        {
            _unitof = unit;
            _repo = repo;

        }

        public async Task<ServiceMessage> AddProduct(AddOrderDto detail)
        {
            var hasproduct = _repo.GetAll(x => x.ProductName.ToLower() == detail.ProductName.ToLower()).Any();

            if (hasproduct)
            {
                return new ServiceMessage
                {
                    IsSucceed = false,
                    Message = "Ürün bulunuyor."
                };

            }

            var productEntity = new ProductEntity
            {
                ProductName = detail.ProductName,
                Price = detail.Price,   
                Brand = detail.Brand,
                StockQuantity = detail.StockQuantity,   
            };

            _repo.Add(productEntity);

            try
            {
                await _unitof.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw new Exception("Ürün eklenemedi");
            }

            return new ServiceMessage
            {
                IsSucceed = true,
                Message = "Eklendi."
            };



        }

        public async Task<ServiceMessage> DeleteProduct(int id)
        {
            var prod = _repo.GetById(id);
            if(prod is null)
            {
                return new ServiceMessage
                {
                    IsSucceed = false,
                    Message = "Ürün bulunamadı"
                };
            }

            _repo.Delete(id);
            try
            {
                await _unitof.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw new Exception("Ürün silinemdi");
            }

            return new ServiceMessage
            {
                IsSucceed = true,
                Message = "silindi."
            };
        }
    }
}