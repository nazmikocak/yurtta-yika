using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The provinces, districts and dormitories a form lets the user choose from.
    /// </summary>
    [AllowAnonymous]
    [Route("konum")]
    public sealed class LocationController : BaseController
    {
        private readonly IServiceManager _service;


        public LocationController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("iller")]
        public async Task<IActionResult> GetCities(CancellationToken ct)
        {
            var response = await _service.Location.GetCitiesAsync(ct);
            return OkResponse(response);
        }


        [HttpGet("ilceler")]
        public async Task<IActionResult> GetDistricts([FromQuery] Guid cityId, CancellationToken ct)
        {
            var response = await _service.Location.GetDistrictsAsync(cityId, ct);
            return OkResponse(response);
        }


        [HttpGet("yurtlar")]
        public async Task<IActionResult> GetDormitories([FromQuery] Guid districtId, CancellationToken ct)
        {
            var response = await _service.Location.GetDormitoriesAsync(districtId, ct);
            return OkResponse(response);
        }
    }
}
