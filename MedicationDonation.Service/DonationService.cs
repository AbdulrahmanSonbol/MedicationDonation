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
    public class DonationService : IDonationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cache;

        private const string PendingDonationsCacheKey = "donations:pending";

        public DonationService(IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
        }
        public async Task<Result<DonationResponseDto>> ApproveDonationAsync(int donationId, string adminId)
        {
            var spec = new GetDonationByIdSpecification(donationId);
            var donation = await _unitOfWork.GetRepository<Donation, int>().GetEntityWithSpecAsync(spec);

            if (donation is null)
                return Result<DonationResponseDto>.Fail(
                    Error.NotFound("Donation.NotFound", "Donation not found"));

            if (donation.Status != ApprovalStatus.Pending)
                return Result<DonationResponseDto>.Fail(
                    Error.Failure(
                        "Donation.AlreadyProcessed",
                        $"This donation cannot be processed. Current status is: {donation.Status}"
                    )
                );

            donation.Status = ApprovalStatus.Approved;
            donation.ApprovedById = adminId;
            donation.ApprovedAt = DateTime.UtcNow;
            donation.UpdatedAt = DateTime.UtcNow;

            donation.Medicine.Quantity += donation.Quantity;
            donation.Medicine.UpdatedAt = DateTime.UtcNow;
            donation.Medicine.MedicineStatus = MedicineStatus.Available;

            _unitOfWork.GetRepository<Donation,int>().Update(donation);
            _unitOfWork.GetRepository<Medicine,int>().Update(donation.Medicine);

            await _unitOfWork.SaveChangeAsync();

            // 5. إبطال الكاش

            var responseDto = _mapper.Map<DonationResponseDto>(donation);
            return Result<DonationResponseDto>.Ok(responseDto);
        }
        
        public async Task<Result<IReadOnlyList<DonationResponseDto>>> GetPendingDonationsAsync()
        {

            var cached = await _cache.GetAsync(PendingDonationsCacheKey);

            if (cached is not null)
            {
                var data = JsonSerializer.Deserialize<List<DonationResponseDto>>(cached);
                return Result<IReadOnlyList<DonationResponseDto>>.Ok(data!);
            }

            var spec = new GetPendingDonationsSpecification();
            var donations = await _unitOfWork.GetRepository<Donation,int>().GetAllAsync(spec);

            var dtos = _mapper.Map<IReadOnlyList<DonationResponseDto>>(donations);

            await _cache.SetAsync(PendingDonationsCacheKey, dtos, TimeSpan.FromMinutes(7));

            return Result<IReadOnlyList<DonationResponseDto>>.Ok(dtos);
        }

        public async Task<Result<DonationResponseDto>> RejectDonationAsync(int donationId, RejectDonationDto dto, string adminId)
        {
            var spec = new GetDonationByIdSpecification(donationId);
            var donation = await _unitOfWork.GetRepository<Donation,int>().GetEntityWithSpecAsync(spec);
            if (donation is null)
                return Result<DonationResponseDto>.Fail(
                    Error.NotFound("Donation.NotFound", "Donation not found"));

            if (donation.Status != ApprovalStatus.Pending)
                return Result<DonationResponseDto>.Fail(
                    Error.Failure(
                        "Donation.AlreadyProcessed",
                        "This donation cannot be rejected because it has already been processed"
                    )
                );

            if (donation.Status != ApprovalStatus.Pending)
                return Result<DonationResponseDto>.Fail(
                    Error.Failure(
                        "Donation.AlreadyProcessed",
                        "This donation cannot be rejected because it has already been processed"
                    )
                );
                
            donation.Status = ApprovalStatus.Rejected;
            donation.RejectionReason = dto.RejectionReason;
            donation.ApprovedById = adminId;
            donation.ApprovedAt = DateTime.UtcNow;
            donation.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.GetRepository<Donation,int>().Update(donation);
            await _unitOfWork.SaveChangeAsync();

            var responseDto = _mapper.Map<DonationResponseDto>(donation);

            return Result<DonationResponseDto>.Ok(responseDto);
        }

        public async Task<Result<DonationResponseDto>> SubmitDonationAsync(SubmitDonationDto dto, string userId)
        {
            var medicine = await _unitOfWork.GetRepository<Medicine,int>().GetByIdAsync(dto.MedicineId);

            if (medicine is null)
                return Result<DonationResponseDto>.Fail(
                    Error.NotFound("Donation.MedicineNotFound", "Medicine not found"));

            if (dto.Quantity <= 0)
                return Result<DonationResponseDto>.Fail(
                    Error.Failure("Donation.InvalidQuantity", "Quantity must be greater than zero"));
                
            var donation = new Donation
            {
                UserId = userId,
                MedicineId = dto.MedicineId,
                Quantity = dto.Quantity,
                Status = ApprovalStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.GetRepository<Donation,int>().AddAsync(donation);
            await _unitOfWork.SaveChangeAsync();

            var spec = new GetDonationByIdSpecification(donation.Id);
            var created = await _unitOfWork.GetRepository<Donation,int>().GetEntityWithSpecAsync(spec);

            var responseDto = _mapper.Map<DonationResponseDto>(created);

            return Result<DonationResponseDto>.Ok(responseDto);
        }

        public async Task<Result<IReadOnlyList<DonationResponseDto>>> GetUserDonationsAsync(string userId)
        {
            var spec = new GetDonationsByUserSpecification(userId);

            var donations = await _unitOfWork.GetRepository<Donation, int>().GetAllAsync(spec);

            var dtos = _mapper.Map<IReadOnlyList<DonationResponseDto>>(donations);

            return Result<IReadOnlyList<DonationResponseDto>>.Ok(dtos);
        }

        public async Task<Result<PaginatedResult<DonationResponseDto>>> GetAllDonationsAsync(DonationQueryParams donationQueryParams)
        {
            var spec = new GetAllDonationsSpecification(donationQueryParams);

            var donations = await _unitOfWork
                .GetRepository<Donation, int>()
                .GetAllAsync(spec);

            var count = await _unitOfWork
                .GetRepository<Donation, int>()
                .CountAsync(spec);

            var dtos = _mapper.Map<IReadOnlyList<DonationResponseDto>>(donations);

            var result = new PaginatedResult<DonationResponseDto>(
                donationQueryParams.PageIndex,
                donationQueryParams.PageSize,
                count,
                dtos
            );

            return Result<PaginatedResult<DonationResponseDto>>.Ok(result);
        }

        public async Task<Result<DonationResponseDto>> GetDonationByIdAsync(int id)
        {
            var spec = new GetDonationByIdSpecification(id);

            var donation = await _unitOfWork
                .GetRepository<Donation, int>()
                .GetEntityWithSpecAsync(spec);

            if (donation is null)
                return Result<DonationResponseDto>.Fail(
                    Error.NotFound("Donation.NotFound", "Donation not found"));

            var dto = _mapper.Map<DonationResponseDto>(donation);

            return Result<DonationResponseDto>.Ok(dto);
        }
    }
}
    