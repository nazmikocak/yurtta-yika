using AutoMapper;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Service.Concrete
{
    public sealed class CityService : ICityService
    {
        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly ICacheProvider _cache;


        public CityService(
            IRepositoryManager repository,
            IMapper mapper,
            ICacheProvider cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }


        /// <inheritdoc />
        public async Task<List<LookupResponseDto>> GetLookupsAsync(CancellationToken ct = default)
        {
            var cities = _cache.Get<List<LookupResponseDto>>("location:cities");
            if (cities is not null)
            {
                return cities;
            }

            cities = _mapper.Map<List<LookupResponseDto>>(await _repository.City.GetLookupsAsync(ct) ?? []);
            _cache.Set("location:cities", cities, CacheDuration);

            return cities;
        }
    }
}
