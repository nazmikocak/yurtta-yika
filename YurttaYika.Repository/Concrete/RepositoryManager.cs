using YurttaYika.Repository.Abstract;

namespace YurttaYika.Repository.Concrete;

public sealed class RepositoryManager : IRepositoryManager
{
    public RepositoryManager(
        ICityRepository cityRepository,
        IDistrictRepository districtRepository,
        IDormitoryRepository dormitoryRepository,
        IDormitoryMembershipRepository dormitoryMembershipRepository,
        IExternalLoginRepository externalLoginRepository,
        IUserRepository userRepository,
        IVerificationTokenRepository verificationTokenRepository)
    {
        City = cityRepository;
        District = districtRepository;
        Dormitory = dormitoryRepository;
        DormitoryMembership = dormitoryMembershipRepository;
        ExternalLogin = externalLoginRepository;
        User = userRepository;
        VerificationToken = verificationTokenRepository;
    }


    public ICityRepository City { get; }
    public IDistrictRepository District { get; }
    public IDormitoryRepository Dormitory { get; }
    public IDormitoryMembershipRepository DormitoryMembership { get; }
    public IExternalLoginRepository ExternalLogin { get; }
    public IUserRepository User { get; }
    public IVerificationTokenRepository VerificationToken { get; }
}
