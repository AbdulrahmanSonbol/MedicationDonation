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
    public class DonationProfile : Profile
    {
        public DonationProfile()
        {
            CreateMap<Donation, DonationResponseDto>()
                .ForMember(dest => dest.MedicineName,
                           opt => opt.MapFrom(src => src.Medicine.Name));
        }
    }
}
