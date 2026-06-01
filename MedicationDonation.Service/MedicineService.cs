using AutoMapper;
using Domain.Contracts;
using Domain.Entities.MedicationModule;
using Service.Exceptions;
using Service.Specifications;
using ServiceAbstraction;
using Shared;
using Shared.CommonResult;
using Shared.DataTransferObject.MedicineDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class MedicineService : IMedicineService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MedicineService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> CreateMedicineAsync(MedicineCreateDto medicineCreateDto)
        {
            var medicine = _mapper.Map<Medicine>(medicineCreateDto);
            await _unitOfWork.GetRepository<Medicine, int>().AddAsync(medicine);
            return await _unitOfWork.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteMedicineAsync(int id)
        {
            var repo = _unitOfWork.GetRepository<Medicine, int>();
            var medicine = await repo.GetByIdAsync(id);

            if (medicine is not null)
            {
                repo.Remove(medicine);
                return await _unitOfWork.SaveChangeAsync() > 0;
            }

            return false;
        }

        public async Task<PaginatedResult<MedicineReadDto>> GetAllMedicineAsync(MedicineQueryParams queryParams)
        {
            var Repo = _unitOfWork.GetRepository<Medicine, int>();
            var Spec = new AvailableMedicineSpecification(queryParams);
            var medicines = await Repo.GetAllAsync(Spec);
            var DataToReturn =  _mapper.Map<IEnumerable<MedicineReadDto>>(medicines);

            var CountSpec = new MedicineCountSpecification(queryParams);
            var CountOfAllMedicines = await Repo.CountAsync(CountSpec);

            return new PaginatedResult<MedicineReadDto>(queryParams.PageIndex, DataToReturn.Count(), CountOfAllMedicines, DataToReturn);
        }

        public async Task<Result<MedicineReadDto>> GetMedicineByIdAsync(int id) 
        {
            var Spec = new AvailableMedicineSpecification(id);
            var medicine = await _unitOfWork.GetRepository<Medicine, int>().GetByIdAsync(Spec);

            if (medicine is null)
                return Error.NotFound("Product.NotFound", $"Product With Id {id} is not found");
            return _mapper.Map<MedicineReadDto>(medicine);
        }

        public async Task<bool> UpdateMedicineAsync(MedicineUpdateDto medicineUpdateDto)
        {
            var existingMedicine = await _unitOfWork.GetRepository<Medicine, int>().GetByIdAsync(medicineUpdateDto.Id);

            if (existingMedicine is not null)
            {
                _mapper.Map(medicineUpdateDto, existingMedicine);

                _unitOfWork.GetRepository<Medicine, int>().Update(existingMedicine);

                return await _unitOfWork.SaveChangeAsync() > 0;
            }

            return false;

        }
    }
}
