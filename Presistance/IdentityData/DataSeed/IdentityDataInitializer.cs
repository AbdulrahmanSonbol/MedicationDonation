using Domain.Contracts;
using Domain.Entities.Identityodule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.IdentityData.DataSeed
{
    public class IdentityDataInitializer : IDataInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataInitializer> _logger;

        public IdentityDataInitializer(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<IdentityDataInitializer> logger
            )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }


        public async Task InitializeAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                   await _roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!_userManager.Users.Any())
                {
                    var User01 = new ApplicationUser()
                    {
                        DisplayName = "Abdulrahman Sonbol",
                        UserName = "AbdulrahmanSonbol",
                        Email = "AbdulrahmanSonbol@gmail.com",
                        PhoneNumber = "01000000000"
                    };

                    await _userManager.CreateAsync(User01, "P@ssw0rd");

                   await _userManager.AddToRoleAsync(User01, "SuperAdmin");
                }

            }
            catch (Exception ex)
            {

                _logger.LogError($"Error While Seeding Identity Database: Message = {ex.Message}");
            }
        }
    }
}
