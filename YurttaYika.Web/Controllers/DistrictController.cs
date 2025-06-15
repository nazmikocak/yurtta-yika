using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The districts a form lets the user choose from.
    /// </summary>
    [AllowAnonymous]
    [Route("konum/ilceler")]
    public sealed class DistrictController : BaseController
    {
        private readonly IServiceManager _service;


        public DistrictController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetLookups([FromQuery] Guid? cityId, CancellationToken ct)
        {
            var response = await _service.District.GetLookupsAsync(cityId, ct);
            return OkResponse(response);
        }
    }
}
