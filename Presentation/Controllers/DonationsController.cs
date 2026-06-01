using Domain.Entities.Identityodule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObject.DonationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Authorize]
    public class DonationsController : ApiBaseController
    {
        private readonly IDonationService _donationService;

        public DonationsController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        [HttpPost]
        [Authorize(Roles = AppRoles.User)]
        public async Task<ActionResult<DonationResponseDto>> SubmitDonation([FromBody] SubmitDonationDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _donationService.SubmitDonationAsync(dto, userId);

            if (result.IsSuccess)
                return CreatedAtAction(nameof(SubmitDonation),
                    new { id = result.Value.Id }, result.Value);

            return HandleResult(result);
        }

        [HttpGet("my")]
        [Authorize(Roles = AppRoles.User)]
        public async Task<ActionResult<IReadOnlyList<DonationResponseDto>>> GetMyDonations()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _donationService.GetUserDonationsAsync(userId);

            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult<PaginatedResult<DonationResponseDto>>> GetAll([FromQuery] DonationQueryParams query)
        {
            var result = await _donationService.GetAllDonationsAsync(query);
            return HandleResult(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult<DonationResponseDto>> GetById(int id)
        {
            var result = await _donationService.GetDonationByIdAsync(id);
            return HandleResult(result);
        }
        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult<DonationResponseDto>> Approve(int id)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _donationService.ApproveDonationAsync(id, adminId);

            return HandleResult(result);
        }

        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult<DonationResponseDto>> Reject(int id, [FromBody] RejectDonationDto dto)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _donationService.RejectDonationAsync(id, dto, adminId);

            return HandleResult(result);
        }

    }
}

