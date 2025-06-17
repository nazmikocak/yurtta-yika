using AutoMapper;
using Microsoft.Extensions.Logging;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Logs;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Service.Concrete
{
    public sealed class DistrictService : IDistrictService
    {
        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly ICacheProvider _cache;
        private readonly ILogger<DistrictService> _logger;


        public DistrictService(
            IRepositoryManager repository,
            IMapper mapper,
            ICacheProvider cache,
            ILogger<DistrictService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
            _logger = logger;
        }


        /// <inheritdoc />
        public async Task<List<LookupResponseDto>> GetLookupsAsync(Guid? cityId, CancellationToken ct = default)
        {
            var districts = _cache.Get<List<LookupResponseDto>>($"location:districts:{cityId}");
            if (districts is not null)
            {
                _logger.DistrictsRead(districts.Count, cityId);
                return districts;
            }

            districts = _mapper.Map<List<LookupResponseDto>>(await _repository.District.GetLookupsAsync(cityId, ct) ?? []);

            // An unknown id has no districts; keeping it would let anyone fill the memory with made-up ids.
            if (districts.Count > 0)
            {
                _cache.Set($"location:districts:{cityId}", districts, CacheDuration);
            }

            _logger.DistrictsRead(districts.Count, cityId);
            return districts;
        }
    }
}
