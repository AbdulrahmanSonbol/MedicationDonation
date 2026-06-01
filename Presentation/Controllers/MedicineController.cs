using Domain.Entities.Enums;
using Domain.Entities.MedicationModule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using ServiceAbstraction;
using Shared;
using Shared.DataTransferObject.MedicineDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineController : ApiBaseController
    {
        private readonly IMedicineService _medicineService;

        public MedicineController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        [Authorize]
        [HttpGet]
        [RedisCache] 
        public async Task<ActionResult<PaginatedResult<MedicineReadDto>>> GetAllmedicines([FromQuery] MedicineQueryParams queryParams)
        {
            var medicines = await _medicineService.GetAllMedicineAsync(queryParams);

            return Ok(medicines);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MedicineReadDto>> GetMedicine(int id)
        {
            var Result = await _medicineService.GetMedicineByIdAsync(id);
            return HandleResult<MedicineReadDto>(Result);
        }


        [HttpPost]
        public async Task<ActionResult> CreateMedicine([FromBody] MedicineCreateDto medicineCreateDto)
        {
            if (medicineCreateDto is null) return BadRequest();

            var result = await _medicineService.CreateMedicineAsync(medicineCreateDto);

            if (result)
                return Ok(new { Message = "Medicine Created Successfully" });

            return BadRequest("Failed to create medicine.");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateMedicine(int id, [FromBody] MedicineUpdateDto medicineUpdateDto)
        {
            if (id != medicineUpdateDto.Id)
                return BadRequest("ID mismatch between URL and Body");

            var result = await _medicineService.UpdateMedicineAsync(medicineUpdateDto);

            if (result)
                return Ok(new { Message = "Medicine Updated Successfully" });

            return NotFound("Medicine not found or update failed.");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMedicine(int id)
        {
            var result = await _medicineService.DeleteMedicineAsync(id);

            if (result)
                return Ok(new { Message = "Medicine Deleted Successfully" });

            return NotFound("Medicine not found.");
        }

    }
}
