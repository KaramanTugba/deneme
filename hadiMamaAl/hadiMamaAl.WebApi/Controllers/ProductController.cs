using hadiMamaAl.Business.Operations.Detail;
using hadiMamaAl.Business.Operations.Detail.Dtos;
using hadiMamaAl.Business.Operations.Product;
using hadiMamaAl.Business.Operations.Product.Dtos;
using hadiMamaAl.Data.Enums;
using hadiMamaAl.WebApi.Modals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace hadiMamaAl.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly IProductService _productServ;
        public ProductController(IProductService productserv)
        {
            _productServ = productserv;
        }

        [HttpPost("AddProduct")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddProduct(AddProductRequest request)
        {
            var addproductdto = new AddOrderDto
            {
                ProductName = request.ProductName,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                FoodTypeType = request.FoodTypeType,
                Brand = request.Brand
            };

            var result = await _productServ.AddProduct(addproductdto);
            if (result.IsSucceed)
                return Ok();
            else
                return BadRequest(result.Message);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>DeleteProduct(int id)
        {
            var result = await _productServ.DeleteProduct(id);
            if (!result.IsSucceed)
                return NotFound(result.Message);
            else
                return Ok();
        }




    }
}
