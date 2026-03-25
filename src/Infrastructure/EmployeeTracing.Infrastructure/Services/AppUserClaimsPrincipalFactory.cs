using System.Security.Claims;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace EmployeeTracing.Infrastructure.Services;

public class AppClaimsPrincipalFactory 
    : UserClaimsPrincipalFactory<AppUser, AppRole>
{
    public AppClaimsPrincipalFactory(
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        IOptions<IdentityOptions> optionsAccessor)
        : base(userManager, roleManager, optionsAccessor) { }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim("FullName", user.NameSurname ?? ""));
        return identity;
    }
}