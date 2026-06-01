using Shared;
using Shared.CommonResult;
using Shared.DataTransferObject.DonationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IDonationService
    {
        Task<Result<DonationResponseDto>> SubmitDonationAsync(SubmitDonationDto dto, string userId);
        Task<Result<IReadOnlyList<DonationResponseDto>>> GetPendingDonationsAsync();
        Task<Result<DonationResponseDto>> ApproveDonationAsync(int donationId, string adminId);
        Task<Result<DonationResponseDto>> RejectDonationAsync(int donationId, RejectDonationDto dto, string adminId);
        Task<Result<IReadOnlyList<DonationResponseDto>>> GetUserDonationsAsync(string userId);
        Task<Result<PaginatedResult<DonationResponseDto>>> GetAllDonationsAsync(DonationQueryParams query);
        Task<Result<DonationResponseDto>> GetDonationByIdAsync(int id);

    }
}