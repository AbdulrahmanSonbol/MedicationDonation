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
    public interface IRequestService
    {
        Task<Result<RequestResponseDto>> SubmitRequestAsync(SubmitRequestDto dto, string userId);
        Task<Result<IReadOnlyList<RequestResponseDto>>> GetPendingRequestsAsync();
        Task<Result<RequestResponseDto>> ApproveRequestAsync(int requestId, string adminId);
        Task<Result<RequestResponseDto>> RejectRequestAsync(int requestId, RejectRequestDto dto, string adminId);
        Task<Result<IReadOnlyList<RequestResponseDto>>> GetUserRequestsAsync(string userId);
        Task<Result<PaginatedResult<RequestResponseDto>>> GetAllRequestsAsync(PaginationParams pagination);
        Task<Result<RequestResponseDto>> GetRequestByIdAsync(int id);
    }
}
