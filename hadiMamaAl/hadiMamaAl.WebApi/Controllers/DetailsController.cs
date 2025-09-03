using hadiMamaAl.Business.Operations.Detail;
using hadiMamaAl.Business.Operations.Detail.Dtos;
using hadiMamaAl.WebApi.Modals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hadiMamaAl.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetailsController : ControllerBase
    {

        private readonly IDetailService _detailServ;
        public DetailsController(IDetailService detailserv)
        {
            _detailServ = detailserv;      
        }

        [HttpPost("AddDetail")]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> AddDetail(AddDetailRequest request)
        {
            var adddetaildto = new AddDetailDto
            {
                Age = request.Age,
                Sterile = request.Sterile,
                type_a = request.type_a

            };

           var result = await _detailServ.AddDetail(adddetaildto);
        if(result.IsSucceed)
                return Ok();
else
                return BadRequest(result.Message);
        }


    }
}
