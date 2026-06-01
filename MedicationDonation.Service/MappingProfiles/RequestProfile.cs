using AutoMapper;
using Domain.Entities.MedicationModule;
using Shared.DataTransferObject.DonationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfiles
{
    public class RequestProfile : Profile
    {
        public RequestProfile()
        {
            CreateMap<Request, RequestResponseDto>()
                .ForMember(dest => dest.MedicineName,
                           opt => opt.MapFrom(src => src.Medicine.Name));
        }
    }
}
