using AutoMapper;
using Domain.Contracts;
using Domain.Entities.Enums;
using Domain.Entities.MedicationModule;
using Service.Specifications;
using ServiceAbstraction;
using Shared;
using Shared.CommonResult;
using Shared.DataTransferObject.DonationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Service
{
    public class RequestService : IRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cache;

        private const string PendingRequestsCacheKey = "requests:pending";

        public RequestService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<Result<RequestResponseDto>> SubmitRequestAsync(
            SubmitRequestDto dto, string userId)
        {
            var medicine = await _unitOfWork.GetRepository<Medicine,int>().GetByIdAsync(dto.MedicineId);

            if (medicine is null)
                return Result<RequestResponseDto>.Fail(
                    Error.NotFound("Request.MedicineNotFound", "Medicine not found.")
                );

            if (medicine.MedicineStatus != MedicineStatus.Available)
                return Result<RequestResponseDto>.Fail(
                    Error.Failure(
                        "Request.MedicineUnavailable",
                        "This medicine is currently not available."
                    )
                );

            if (dto.RequestedQuantity < 1 || dto.RequestedQuantity > 3)
                return Result<RequestResponseDto>.Fail(
                    Error.validation(
                        "Request.InvalidQuantity",
                        "Requested quantity must be between 1 and 3."
                    )
                );

            var request = new Request
            {
                UserId = userId,
                MedicineId = dto.MedicineId,
                RequestedQuantity = dto.RequestedQuantity,
                Status = ApprovalStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.GetRepository<Request,int>().AddAsync(request);
            await _unitOfWork.SaveChangeAsync();

            var spec = new GetRequestByIdSpecification(request.Id);

            var created = await _unitOfWork.GetRepository<Request, int>().GetEntityWithSpecAsync(spec);

            var responseDto = _mapper.Map<RequestResponseDto>(created);

            return Result<RequestResponseDto>.Ok(responseDto);
        }

        public async Task<Result<IReadOnlyList<RequestResponseDto>>> GetPendingRequestsAsync()
        {
            var cached = await _cache.GetAsync(PendingRequestsCacheKey);

            if (cached is not null)
            {
                var data = JsonSerializer.Deserialize<List<RequestResponseDto>>(cached);
                return Result<IReadOnlyList<RequestResponseDto>>.Ok(data!);
            }

            var spec = new GetPendingRequestsSpecification();
            var requests = await _unitOfWork.GetRepository<Request,int>().GetAllAsync(spec);

            var dtos = _mapper.Map<IReadOnlyList<RequestResponseDto>>(requests);

            await _cache.SetAsync(PendingRequestsCacheKey, dtos, TimeSpan.FromMinutes(7));

            return Result<IReadOnlyList<RequestResponseDto>>.Ok(dtos);
        }

        public async Task<Result<RequestResponseDto>> ApproveRequestAsync(
            int requestId, string adminId)
        {
            var spec = new GetRequestByIdSpecification(requestId);
            var request = await _unitOfWork.GetRepository<Request,int>().GetEntityWithSpecAsync(spec);

            if (request is null)
                return Result<RequestResponseDto>.Fail(
                    Error.NotFound("Request.NotFound", "Request not found.")
                );

            if (request.Status != ApprovalStatus.Pending)
                return Result<RequestResponseDto>.Fail(
                    Error.Failure(
                        "Request.AlreadyProcessed",
                        "This request has already been processed."
                    )
                );

            if (request.Medicine.Quantity < request.RequestedQuantity)
            {
                request.Status = ApprovalStatus.Rejected;
                request.RejectionReason = "Insufficient stock for the requested quantity";
                request.ApprovedById = adminId;
                request.ApprovedAt = DateTime.UtcNow;
                request.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.GetRepository<Request, int>().Update(request);
                await _unitOfWork.SaveChangeAsync();
                return Result<RequestResponseDto>.Fail(
                      Error.Failure("Request.InsufficientQuantity",
                           $"Available quantity ({request.Medicine.Quantity}) is less than requested quantity ({request.RequestedQuantity})."
                      )
                );
            }

                request.Medicine.Quantity -= request.RequestedQuantity;
                request.Medicine.UpdatedAt = DateTime.UtcNow;

            if (request.Medicine.Quantity == 0)
                request.Medicine.MedicineStatus = MedicineStatus.Donated;

            request.Status = ApprovalStatus.Approved;
            request.ApprovedById = adminId;
            request.ApprovedAt = DateTime.UtcNow;
            request.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.GetRepository<Request,int>().Update(request);
            _unitOfWork.GetRepository<Medicine,int>().Update(request.Medicine);

            await _unitOfWork.SaveChangeAsync();
            //await _cache.RemoveAsync(PendingRequestsCacheKey);

            var responseDto = _mapper.Map<RequestResponseDto>(request);
            return Result<RequestResponseDto>.Ok(responseDto);
        }

        public async Task<Result<RequestResponseDto>> RejectRequestAsync(
            int requestId, RejectRequestDto dto, string adminId)
        {
            var spec = new GetRequestByIdSpecification(requestId);
            var request = await _unitOfWork.GetRepository<Request,int>().GetEntityWithSpecAsync(spec);

            if (request is null)
                return Result<RequestResponseDto>.Fail(
                    Error.NotFound("Request.NotFound", "Request not found")
                );

            if (request.Status != ApprovalStatus.Pending)
                return Result<RequestResponseDto>.Fail(
                    Error.Failure(
                        "Request.AlreadyProcessed",
                        "This request has already been processed and cannot be rejected"
                    )
                );

            if (string.IsNullOrWhiteSpace(dto.RejectionReason))
                return Result<RequestResponseDto>.Fail(
                    Error.validation(
                        "Request.ReasonRequired",
                        "Rejection reason is required."
                    )
                );

            request.Status = ApprovalStatus.Rejected;
            request.RejectionReason = dto.RejectionReason;
            request.ApprovedById = adminId;
            request.ApprovedAt = DateTime.UtcNow;
            request.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.GetRepository<Request,int>().Update(request);
            await _unitOfWork.SaveChangeAsync();
            //await _cache.RemoveAsync(PendingRequestsCacheKey);

            var responseDto = _mapper.Map<RequestResponseDto>(request);
            return Result<RequestResponseDto>.Ok(responseDto);
        }

        public async Task<Result<IReadOnlyList<RequestResponseDto>>> GetUserRequestsAsync(string userId)
        {
            var spec = new GetRequestsByUserSpecification(userId);

            var requests = await _unitOfWork
                .GetRepository<Request, int>()
                .GetAllAsync(spec);

            var dtos = _mapper.Map<IReadOnlyList<RequestResponseDto>>(requests);

            return Result<IReadOnlyList<RequestResponseDto>>.Ok(dtos);
        }

        public async Task<Result<PaginatedResult<RequestResponseDto>>> GetAllRequestsAsync(PaginationParams pagination)
        {
            var spec = new GetAllRequestsSpecification(pagination);

            var requests = await _unitOfWork
                .GetRepository<Request, int>()
                .GetAllAsync(spec);

            var count = await _unitOfWork
                .GetRepository<Request, int>()
                .CountAsync(spec);

            var dtos = _mapper.Map<IReadOnlyList<RequestResponseDto>>(requests);

            var result = new PaginatedResult<RequestResponseDto>(
                pagination.PageIndex,
                pagination.PageSize,
                count,
                dtos
            );

            return Result<PaginatedResult<RequestResponseDto>>.Ok(result);
        }

        public async Task<Result<RequestResponseDto>> GetRequestByIdAsync(int id)
        {
            var spec = new GetRequestByIdSpecification(id);

            var request = await _unitOfWork
                .GetRepository<Request, int>()
                .GetEntityWithSpecAsync(spec);

            if (request is null)
                return Result<RequestResponseDto>.Fail(
                    Error.NotFound("Request.NotFound", "Request not found"));

            var dto = _mapper.Map<RequestResponseDto>(request);

            return Result<RequestResponseDto>.Ok(dto);
        }

    }
}


