using Domain.Contracts;
using Domain.Entities.Identityodule;
using Domain.Entities.MedicationModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceAbstraction;
using Shared.DataTransferObject.DashboardDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Service.Specifications;

namespace Service
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardService(IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            var medicineRepo = _unitOfWork.GetRepository<Medicine, int>();
            var userRepo = _userManager.Users;

            var totalDonations = await medicineRepo.CountAsync(
                specifications: new CountSpec<Medicine, int>(x => true)
            );

            var totalUsers = await userRepo.CountAsync();

            var expiredMedicines = await medicineRepo.CountAsync(
                new CountSpec<Medicine, int>(x =>
                    x.ExpiryDate < DateTime.UtcNow)
            );

            return new DashboardSummaryDto
            {
                TotalDonations = totalDonations,
                TotalUsers = totalUsers,
                ExpiredMedicines = expiredMedicines
            };
        }

    
    }
}
