using EmployeeTracing.Application.Repositories.DepartmentRepo;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Persistence.Services;

public class IdentityService : IIdentityService
{ 
    private readonly IDepartmentReadRepo _departmentReadRepo;

    public IdentityService(IDepartmentReadRepo departmentReadRepo)
    {
        _departmentReadRepo = departmentReadRepo;
    }

    public async Task SeedAdminAsync(IServiceProvider sp)
    {
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();
        var roleManager = sp.GetRequiredService<RoleManager<AppRole>>();
        var config = sp.GetRequiredService<IConfiguration>();

        var adminUserName = config["Admin:UserName"];
        var adminName = config["Admin:NameSurname"];
        var adminEmail    = config["Admin:Email"];
        var adminPassword = config["Admin:Password"];
        var adminPhoneNumber = config["Admin:PhoneNumber"];
        var adminDepartment = config["Admin:Department"];
        

        const string adminRole = "Admin";

        // Rol yoksa oluştur
        if (!await roleManager.RoleExistsAsync(adminRole))
            await roleManager.CreateAsync(new AppRole { Name = adminRole });

        // Kullanıcıyı kontrol et
        var user = await userManager.FindByEmailAsync(adminEmail);
        var department = await  _departmentReadRepo.GetWhere(x=>x.DepartmentName==adminDepartment).FirstOrDefaultAsync();
        var departmentId = department?.Id;
        if (user == null)
        { 
              user=AppUser.Create(Guid.NewGuid().ToString(), 
                 adminName,
                 adminUserName,
                 adminEmail,
                 adminPhoneNumber,
                 true,
                 departmentId);


             var result = await userManager.CreateAsync(user, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, adminRole);
        }
    }
}