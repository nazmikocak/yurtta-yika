namespace YurttaYika.Repository.Abstract;

/// <summary>
/// Gives the services access to all repositories.
/// </summary>
public interface IRepositoryManager
{
    ICityRepository City { get; }
    IDistrictRepository District { get; }
    IDormitoryRepository Dormitory { get; }
    IDormitoryMembershipRepository DormitoryMembership { get; }
    IExternalLoginRepository ExternalLogin { get; }
    IUserRepository User { get; }
    IVerificationTokenRepository VerificationToken { get; }
}
