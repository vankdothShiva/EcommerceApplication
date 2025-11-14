using Mango.Services.CouponAPI.Data;
using Mango.Services.CouponAPI.Model.DTO;
using Mango.Services.CouponAPI.Repository;
using Mango.Services.CouponAPI.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mango.Services.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private static AppDbContext _appDbContext;
        private static ICoupon _couponService;
        public CouponController(AppDbContext appDbContext, ICoupon couponService)
        {
            _appDbContext = appDbContext;
            _couponService = couponService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
          var data=  await _couponService.GetAll();
            return Ok(data.Result);
        }

        [HttpGet("GetAllCoupon")]
        public async Task<IActionResult> GetAllCoupon(string couponCode)
        {
           var data= await _couponService.GetCouponByCode(couponCode);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> post([FromBody] CouponDTO couponDTO)
        {
          var data=  _couponService.Post(couponDTO);
            return Ok(data);
        }
        [HttpPut]
        public async Task<IActionResult> PUT(int id, CouponDTO couponDTO)
        {
            var data = _couponService.Put(id,couponDTO);
            return Ok(data);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var data = _couponService.Delete(id);
            return Ok(data);
        }

    }
}
