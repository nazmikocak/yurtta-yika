using AutoMapper;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;

namespace YurttaYika.Service.Concrete;

public sealed class UserService : IUserService
{
    private readonly IRepositoryManager _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;


    public UserService(
        IRepositoryManager repository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }


    /// <inheritdoc />
    public async Task<PaginationResponseDto<UserResponseDto>> GetAllAsync(UserFilterRequestDto request, CancellationToken ct = default)
    {
        var page = await _repository.User.GetAllAsync(
            request.Search?.Trim(), request.Role, request.DormitoryId, request.IsActive, request.Sort, request.Direction, request.Page, request.PageSize, ct);

        return new PaginationResponseDto<UserResponseDto>
        {
            Items = _mapper.Map<List<UserResponseDto>>(page?.Items ?? []),
            Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = page?.TotalCount ?? 0 }
        };
    }


    /// <inheritdoc />
    public async Task UpdateActiveAsync(Guid id, UpdateUserActiveRequestDto request, CancellationToken ct = default)
    {
        var user = await _repository.User.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Kullanıcı bulunamadı.", ErrorCodes.UserNotFound);
        if (user.Role is UserRole.SuperAdmin)
        {
            throw new ConflictException("Süper admin hesabı buradan değiştirilemez.", ErrorCodes.ProtectedAccount);
        }

        await _unitOfWork.BeginAsync(ct);
        try
        {
            await _repository.User.UpdateActiveAsync(user.Id, request.IsActive!.Value, _unitOfWork, ct);

            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }


    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _repository.User.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Kullanıcı bulunamadı.", ErrorCodes.UserNotFound);
        if (user.Role is UserRole.SuperAdmin)
        {
            throw new ConflictException("Süper admin hesabı buradan değiştirilemez.", ErrorCodes.ProtectedAccount);
        }

        await _unitOfWork.BeginAsync(ct);
        try
        {
            await _repository.User.DeleteAsync(user.Id, _unitOfWork, ct);

            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
}
