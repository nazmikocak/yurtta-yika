namespace YurttaYika.Repository.Abstract;

/// <summary>
/// Gives the services access to all repositories.
/// </summary>
public interface IRepositoryManager
{
    IAttendantRepository Attendant { get; }
    ICityRepository City { get; }
    IDistrictRepository District { get; }
    IDormitoryRepository Dormitory { get; }
    IDormitoryMembershipRepository DormitoryMembership { get; }
    IExternalLoginRepository ExternalLogin { get; }
    IStudentRepository Student { get; }
    IUserRepository User { get; }
    IVerificationTokenRepository VerificationToken { get; }
}
