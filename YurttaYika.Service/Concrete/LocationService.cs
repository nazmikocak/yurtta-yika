using AutoMapper;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Service.Concrete
{
    public sealed class LocationService : ILocationService
    {
        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly ICacheProvider _cache;


        public LocationService(IRepositoryManager repository, IMapper mapper, ICacheProvider cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<CityResponseDto>> GetCitiesAsync(CancellationToken ct = default)
        {
            var cities = _cache.Get<List<CityResponseDto>>("location:cities");
            if (cities is not null)
            {
                return cities;
            }

            cities = _mapper.Map<List<CityResponseDto>>(await _repository.City.GetAllAsync(ct) ?? []);
            _cache.Set("location:cities", cities, CacheDuration);

            return cities;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<DistrictResponseDto>> GetDistrictsAsync(Guid cityId, CancellationToken ct = default)
        {
            var districts = _cache.Get<List<DistrictResponseDto>>($"location:districts:{cityId}");
            if (districts is not null)
            {
                return districts;
            }

            districts = _mapper.Map<List<DistrictResponseDto>>(await _repository.District.GetAllByCityIdAsync(cityId, ct) ?? []);

            // An unknown id has no districts; keeping it would let anyone fill the memory with made-up ids.
            if (districts.Count > 0)
            {
                _cache.Set($"location:districts:{cityId}", districts, CacheDuration);
            }

            return districts;
        }


        /// <inheritdoc />
        public async Task<IReadOnlyList<DormitoryOptionResponseDto>> GetDormitoriesAsync(Guid districtId, CancellationToken ct = default)
        {
            var dormitories = await _repository.Dormitory.GetAllByDistrictIdAsync(districtId, ct)
                ?? [];

            return _mapper.Map<List<DormitoryOptionResponseDto>>(dormitories);
        }
    }
}
