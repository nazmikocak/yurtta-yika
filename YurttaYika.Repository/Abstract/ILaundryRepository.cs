using YurttaYika.Entity.Models;

namespace YurttaYika.Repository.Abstract
{
    public interface ILaundryRepository : IRepositoryBase<Laundry>
    {
        Task<IEnumerable<Laundry>> GetLaundriesByDormitoryAsync(int dormitoryId);
    }
}