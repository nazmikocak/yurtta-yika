using AutoMapper;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Entity.Models;
using YurttaYika.Repository.Abstract;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;

namespace YurttaYika.Service.Concrete
{
    public sealed class ContactMessageService : IContactMessageService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public ContactMessageService(IRepositoryManager repository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<ContactMessageResponseDto>> GetAllAsync(ContactMessageFilterRequestDto request, CancellationToken ct = default)
        {
            var search = request.Search?.Trim();
            var messages = await _repository.ContactMessage.GetAllAsync(search, request.Topic, request.IsRead, request.Page, request.PageSize, ct) ?? [];
            var totalCount = await _repository.ContactMessage.GetCountAsync(search, request.Topic, request.IsRead, ct);

            return new PaginationResponseDto<ContactMessageResponseDto>
            {
                Items = _mapper.Map<List<ContactMessageResponseDto>>(messages),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<ContactMessageResponseDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var message = await _repository.ContactMessage.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Mesaj bulunamadı.", ErrorCodes.ContactMessageNotFound);

            return _mapper.Map<ContactMessageResponseDto>(message);
        }


        /// <inheritdoc />
        public async Task CreateAsync(CreateContactMessageRequestDto request, CancellationToken ct = default)
        {
            var asksForDormitory = request.Topic is ContactTopic.NewDormitory;
            if (asksForDormitory && (string.IsNullOrWhiteSpace(request.DormitoryName) || string.IsNullOrWhiteSpace(request.Location)))
            {
                throw new BadRequestException("Yurdunuzun adını, ilini ve ilçesini girin.", ErrorCodes.ContactDormitoryMissing);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.ContactMessage.CreateAsync(new ContactMessage
                {
                    Id = Guid.NewGuid(),
                    Topic = request.Topic!.Value,
                    FullName = request.FullName.Trim(),
                    Email = request.Email.Trim(),
                    DormitoryName = asksForDormitory ? request.DormitoryName!.Trim() : null,
                    Location = asksForDormitory ? request.Location!.Trim() : null,
                    Message = request.Message.Trim()
                }, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }


        /// <inheritdoc />
        public async Task<ContactMessageResponseDto> UpdateAsync(Guid id, UpdateContactMessageRequestDto request, CancellationToken ct = default)
        {
            var message = await _repository.ContactMessage.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Mesaj bulunamadı.", ErrorCodes.ContactMessageNotFound);

            message.ReadAt = request.IsRead!.Value ? message.ReadAt ?? DateTime.UtcNow : null;

            await _unitOfWork.BeginAsync(ct);
            try
            {
                message = await _repository.ContactMessage.UpdateAsync(message, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            return _mapper.Map<ContactMessageResponseDto>(message);
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var message = await _repository.ContactMessage.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Mesaj bulunamadı.", ErrorCodes.ContactMessageNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.ContactMessage.DeleteAsync(message.Id, _unitOfWork, ct);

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
