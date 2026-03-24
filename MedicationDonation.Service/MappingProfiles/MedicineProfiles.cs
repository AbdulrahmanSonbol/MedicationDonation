using AutoMapper;
using Domain.Entities.MedicationModule;
using Shared.DataTransferObject.MedicineDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfiles
{
    public class MedicineProfiles : Profile
    {
        public MedicineProfiles()
        {
            CreateMap<Medicine, MedicineReadDto>();

            // Create DTO -> Entity
            CreateMap<MedicineCreateDto, Medicine>();

            // Update DTO -> Entity
            CreateMap<MedicineUpdateDto, Medicine>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
        }
    }
}
