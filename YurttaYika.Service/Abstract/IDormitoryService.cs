using YurttaYika.Entity.Models;

namespace YurttaYika.Service.Abstract
{
    public interface IDormitoryService
    {
        Task<IEnumerable<Dormitory>> GetAllDormitoriesAsync();

        Task<Dormitory> GetDormitoryByIdAsync(int dormitoryId);

        Task CreateDormitoryAsync(Dormitory dormitory);

        Task UpdateDormitoryAsync(int dormitoryId, Dormitory dormitoryForUpdate);

        Task DeleteDormitoryAsync(int dormitoryId);
    }
}