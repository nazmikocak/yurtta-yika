using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The provinces a form lets the user choose from.
    /// </summary>
    [AllowAnonymous]
    [Route("konum/iller")]
    public sealed class CityController : BaseController
    {
        private readonly IServiceManager _service;


        public CityController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetLookups(CancellationToken ct)
        {
            var response = await _service.City.GetLookupsAsync(ct);
            return OkResponse(response);
        }
    }
}
