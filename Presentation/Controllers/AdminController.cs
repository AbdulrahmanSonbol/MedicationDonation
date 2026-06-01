using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObject.DonationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : ApiBaseController
    {

        private readonly IDonationService _donationService;
        private readonly IRequestService _requestService;

        public AdminController(
            IDonationService donationService,
            IRequestService requestService)
        {
            _donationService = donationService;
            _requestService = requestService;
        }


        [HttpGet("pending-donations")]
        public async Task<ActionResult<IReadOnlyList<DonationResponseDto>>> GetPendingDonations()
        {
            var result = await _donationService.GetPendingDonationsAsync();

            return HandleResult(result);
        }

        [HttpPost("donations/{id:int}/approve")]
        public async Task<ActionResult<DonationResponseDto>> ApproveDonation(int id)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _donationService.ApproveDonationAsync(id, adminId);

            return HandleResult(result);
        }

        [HttpPost("donations/{id:int}/reject")]
        public async Task<ActionResult<DonationResponseDto>> RejectDonation(int id, [FromBody] RejectDonationDto dto)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _donationService.RejectDonationAsync(id, dto, adminId);

            return HandleResult(result);
        }

        [HttpGet("pending-requests")]
        public async Task<ActionResult<IReadOnlyList<RequestResponseDto>>> GetPendingRequests()
        {
            var result = await _requestService.GetPendingRequestsAsync();

            return HandleResult(result);
        }

        [HttpPost("requests/{id:int}/approve")]
        public async Task<ActionResult<RequestResponseDto>> ApproveRequest(int id)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _requestService.ApproveRequestAsync(id, adminId);

            return HandleResult(result);
        }

        [HttpPost("requests/{id:int}/reject")]
        public async Task<ActionResult<RequestResponseDto>> RejectRequest(int id, [FromBody] RejectRequestDto dto)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _requestService.RejectRequestAsync(id, dto, adminId);

            return HandleResult(result);
        }
    }
}
