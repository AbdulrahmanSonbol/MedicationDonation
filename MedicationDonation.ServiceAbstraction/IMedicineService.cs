using Shared;
using Shared.CommonResult;
using Shared.DataTransferObject.MedicineDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IMedicineService
    {
        Task<PaginatedResult<MedicineReadDto>> GetAllMedicineAsync(MedicineQueryParams queryParams);

        Task<Result<MedicineReadDto>> GetMedicineByIdAsync(int id);

        Task<bool> CreateMedicineAsync(MedicineCreateDto medicineCreateDto);

        Task<bool> UpdateMedicineAsync(MedicineUpdateDto medicineUpdateDto);

        Task<bool> DeleteMedicineAsync(int id);

    }
}
