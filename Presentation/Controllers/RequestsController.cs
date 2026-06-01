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
    public class RequestsController : ApiBaseController
    {
        private readonly IRequestService _requestService;

        public RequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        [HttpPost]
        [Authorize(Roles = AppRoles.User)]
        public async Task<IActionResult> Submit([FromBody] SubmitRequestDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _requestService.SubmitRequestAsync(dto, userId);

            return result.IsSuccess
             ? Ok(result.Value)
             : HandleProblem(result.Errors);
        }

        [HttpGet("my")]
        [Authorize(Roles = AppRoles.User)]
        public async Task<IActionResult> GetMyRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _requestService.GetUserRequestsAsync(userId);

            return result.IsSuccess 
                ? Ok(result.Value)
                : HandleProblem(result.Errors);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult<PaginatedResult<RequestResponseDto>>> GetAll([FromQuery] PaginationParams pagination)
        {
            var result = await _requestService.GetAllRequestsAsync(pagination);

            return HandleResult(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult<RequestResponseDto>> GetById(int id)
        {
            var result = await _requestService.GetRequestByIdAsync(id);

            return HandleResult(result);
        }

        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult<RequestResponseDto>> Approve(int id)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _requestService.ApproveRequestAsync(id, adminId);

            return HandleResult(result);
        }

        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<ActionResult<RequestResponseDto>> Reject(int id, [FromBody] RejectRequestDto dto)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await _requestService.RejectRequestAsync(id, dto, adminId);

            return HandleResult(result);
        }
    }
}