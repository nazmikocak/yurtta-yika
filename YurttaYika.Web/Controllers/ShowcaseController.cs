using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The page that shows every shared component. It exists only in the Development environment.
    /// </summary>
    [AllowAnonymous]
    [Route("tasarim")]
    public sealed class ShowcaseController : BaseController
    {
        private static readonly string[] FirstNames = ["Ayşe", "Mehmet", "Zeynep", "Can", "Elif", "Burak", "İrem", "Deniz", "Şeyma", "Ömer", "Gül"];
        private static readonly string[] LastNames = ["Yılmaz", "Kaya", "Çelik", "Öztürk", "Şahin"];
        private static readonly string[] Statuses = ["Approved", "Pending", "Rejected"];

        private static readonly ShowcaseRowResponseDto[] Rows = Enumerable.Range(1, 55)
            .Select(id => new ShowcaseRowResponseDto(
                id,
                $"{FirstNames[id % FirstNames.Length]} {LastNames[id % LastNames.Length]}",
                $"ogrenci{id}@example.com",
                $"{(char)('A' + (id % 3))}-{100 + id}",
                Statuses[id % 7 % 3]))
            .ToArray();

        private readonly IWebHostEnvironment _environment;


        public ShowcaseController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }


        /// <inheritdoc />
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!_environment.IsDevelopment())
            {
                context.Result = NotFound();
            }
        }


        [HttpGet]
        public IActionResult Index()
            => View(new ShowcaseRequestDto { StartDate = new DateTime(2025, 6, 16) });


        [HttpGet("liste")]
        public IActionResult GetRows(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? status = null,
            [FromQuery] string? sort = null,
            [FromQuery] string? direction = null)
        {
            var culture = CultureInfo.GetCultureInfo("tr-TR");
            var rows = Rows
                .Where(row => search is null || culture.CompareInfo.IndexOf(row.FullName, search, CompareOptions.IgnoreCase) >= 0)
                .Where(row => status is null || row.Status.Equals(status))
                .OrderBy(row => sort switch { "roomNumber" => row.RoomNumber, "fullName" => row.FullName, _ => string.Empty }, StringComparer.Create(culture, ignoreCase: true))
                .ToList();

            if (string.Equals(direction, "desc", StringComparison.Ordinal))
            {
                rows.Reverse();
            }

            return OkResponse(new PaginationResponseDto<ShowcaseRowResponseDto>
            {
                Items = rows.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                Pagination = new ApiPaginationDto { Page = page, PageSize = pageSize, TotalCount = rows.Count }
            });
        }


        [HttpPost("kaydet")]
        public IActionResult Save([FromBody] ShowcaseRequestDto request)
            => OkResponse($"{request.FullName} için örnek kayıt alındı.");
    }
}
