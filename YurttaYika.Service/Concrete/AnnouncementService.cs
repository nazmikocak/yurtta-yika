using AutoMapper;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Service.Utilities;

namespace YurttaYika.Service.Concrete
{
    public sealed class AnnouncementService : IAnnouncementService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMailClient _mailClient;


        public AnnouncementService(IRepositoryManager repository, IUnitOfWork unitOfWork, IMapper mapper, IMailClient mailClient)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _mailClient = mailClient;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<AnnouncementResponseDto>> GetAllAsync(Guid userId, AnnouncementFilterRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.UserNotFound);
            var dormitory = user.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null && user.Role is not UserRole.SuperAdmin)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var announcements = await _repository.Announcement.GetAllByDormitoryIdAsync(dormitory?.Id, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.Announcement.GetCountByDormitoryIdAsync(dormitory?.Id, ct);

            return new PaginationResponseDto<AnnouncementResponseDto>
            {
                Items = _mapper.Map<List<AnnouncementResponseDto>>(announcements),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<AnnouncementResponseDto> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.UserNotFound);
            var dormitory = user.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null && user.Role is not UserRole.SuperAdmin)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var announcement = await _repository.Announcement.GetByIdAsync(id, ct);
            if (announcement is null || !Equals(announcement.DormitoryId, dormitory?.Id))
            {
                throw new NotFoundException("Duyuru bulunamadı.", ErrorCodes.AnnouncementNotFound);
            }

            return _mapper.Map<AnnouncementResponseDto>(announcement);
        }


        /// <inheritdoc />
        public async Task<AnnouncementResponseDto> CreateAsync(Guid userId, CreateAnnouncementRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.UserNotFound);
            var dormitory = user.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null && user.Role is not UserRole.SuperAdmin)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var startsAt = TurkeyTimeConverter.ToUtc(request.StartsAt!.Value);
            var endsAt = TurkeyTimeConverter.ToUtc(request.EndsAt!.Value);
            if (endsAt <= startsAt)
            {
                throw new BadRequestException("Bitiş zamanı başlangıçtan sonra olmalıdır.", ErrorCodes.InvalidAnnouncementDates);
            }

            if (endsAt <= DateTime.UtcNow)
            {
                throw new BadRequestException("Bitiş zamanı geçmişte olamaz.", ErrorCodes.InvalidAnnouncementDates);
            }

            // The clock of the browser may be a little ahead.
            if (request.SendsEmail && startsAt > DateTime.UtcNow.AddMinutes(5))
            {
                throw new BadRequestException("İleri tarihli duyurular e-posta ile gönderilemez. Başlangıcı şimdiye alın veya e-posta seçeneğini kapatın.", ErrorCodes.AnnouncementEmailNotPossible);
            }

            Announcement announcement;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                announcement = await _repository.Announcement.CreateAsync(new Announcement
                {
                    Id = Guid.NewGuid(),
                    DormitoryId = dormitory?.Id,
                    AuthorId = userId,
                    Title = request.Title.Trim(),
                    Body = request.Body.Trim(),
                    StartsAt = startsAt,
                    EndsAt = endsAt,
                    SendsEmail = request.SendsEmail
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            if (announcement.SendsEmail)
            {
                var recipients = await _repository.User.GetAllAnnouncementRecipientsAsync(dormitory?.Id, ct) ?? [];
                var unsentCount = await _mailClient.SendAnnouncementAsync([.. recipients.Select(recipient => recipient.Email)], announcement.Title, announcement.Body, dormitory?.Name ?? "Yurtta Yıka");
                if (unsentCount > 0)
                {
                    throw new BadGatewayException($"Duyuru yayımlandı ancak {unsentCount} kişiye e-posta gönderilemedi.", ErrorCodes.EmailNotSent);
                }
            }

            return _mapper.Map<AnnouncementResponseDto>(announcement);
        }


        /// <inheritdoc />
        public async Task<AnnouncementResponseDto> UpdateAsync(Guid userId, Guid id, UpdateAnnouncementRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.UserNotFound);
            var dormitory = user.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null && user.Role is not UserRole.SuperAdmin)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var announcement = await _repository.Announcement.GetByIdAsync(id, ct);
            if (announcement is null || !Equals(announcement.DormitoryId, dormitory?.Id))
            {
                throw new NotFoundException("Duyuru bulunamadı.", ErrorCodes.AnnouncementNotFound);
            }

            var startsAt = TurkeyTimeConverter.ToUtc(request.StartsAt!.Value);
            var endsAt = TurkeyTimeConverter.ToUtc(request.EndsAt!.Value);
            if (endsAt <= startsAt)
            {
                throw new BadRequestException("Bitiş zamanı başlangıçtan sonra olmalıdır.", ErrorCodes.InvalidAnnouncementDates);
            }

            announcement.Title = request.Title.Trim();
            announcement.Body = request.Body.Trim();
            announcement.StartsAt = startsAt;
            announcement.EndsAt = endsAt;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                announcement = await _repository.Announcement.UpdateAsync(announcement, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            return _mapper.Map<AnnouncementResponseDto>(announcement);
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid userId, Guid id, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException("Hesabınız bulunamadı.", ErrorCodes.UserNotFound);
            var dormitory = user.Membership is { Status: MembershipStatus.Approved } ? user.Membership.Dormitory : null;
            if (dormitory is null && user.Role is not UserRole.SuperAdmin)
            {
                throw new NotFoundException("Yöneticisi olduğunuz yurt bulunamadı.", ErrorCodes.DormitoryNotFound);
            }

            var announcement = await _repository.Announcement.GetByIdAsync(id, ct);
            if (announcement is null || !Equals(announcement.DormitoryId, dormitory?.Id))
            {
                throw new NotFoundException("Duyuru bulunamadı.", ErrorCodes.AnnouncementNotFound);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.Announcement.DeleteAsync(announcement.Id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }


        /// <inheritdoc />
        public async Task<List<AnnouncementNotificationResponseDto>> GetNotificationsAsync(Guid userId, CancellationToken ct = default)
        {
            var announcements = await _repository.Announcement.GetAllByUserIdAsync(userId, ct) ?? [];

            return _mapper.Map<List<AnnouncementNotificationResponseDto>>(announcements);
        }


        /// <inheritdoc />
        public async Task ReadNotificationsAsync(Guid userId, CancellationToken ct = default)
        {
            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.AnnouncementRead.BulkCreateAsync(userId, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }
    }
}
