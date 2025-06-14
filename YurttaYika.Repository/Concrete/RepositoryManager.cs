using YurttaYika.Repository.Abstract;

namespace YurttaYika.Repository.Concrete;

public sealed class RepositoryManager : IRepositoryManager
{
    public RepositoryManager(
        IAttendantRepository attendantRepository,
        ICityRepository cityRepository,
        IDistrictRepository districtRepository,
        IDormitoryRepository dormitoryRepository,
        IDormitoryMembershipRepository dormitoryMembershipRepository,
        IExternalLoginRepository externalLoginRepository,
        IStudentRepository studentRepository,
        IUserRepository userRepository,
        IVerificationTokenRepository verificationTokenRepository)
    {
        Attendant = attendantRepository;
        City = cityRepository;
        District = districtRepository;
        Dormitory = dormitoryRepository;
        DormitoryMembership = dormitoryMembershipRepository;
        ExternalLogin = externalLoginRepository;
        Student = studentRepository;
        User = userRepository;
        VerificationToken = verificationTokenRepository;
    }


    public IAttendantRepository Attendant { get; }
    public ICityRepository City { get; }
    public IDistrictRepository District { get; }
    public IDormitoryRepository Dormitory { get; }
    public IDormitoryMembershipRepository DormitoryMembership { get; }
    public IExternalLoginRepository ExternalLogin { get; }
    public IStudentRepository Student { get; }
    public IUserRepository User { get; }
    public IVerificationTokenRepository VerificationToken { get; }
}
