    using System.Security.Claims;
using System.Text;
using EmployeeTracing.Application;
using EmployeeTracing.Application.Features.Commands.Employee.CreateEmployee;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Infrastructure;
using EmployeeTracing.MVC.Filters;
using EmployeeTracing.Persistence;
using EmployeeTracing.Persistence.Context;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<RolePermissionFilter>();
});
builder.Services.AddValidatorsFromAssemblyContaining<CreateEmployeeCommandValidator>();

// Eğer pipeline’da otomatik çalışmasını istersen:
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddAuthentication()
    .AddJwtBearer("Admin", options =>
        options.TokenValidationParameters = new()
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecurityKey"])),
            LifetimeValidator = (notBefore, expires, securityToken, validationParameters) =>
                expires != null ? expires > DateTime.UtcNow : false,
            NameClaimType = "fullName",
            
        
        });
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();
builder.Services.AddHealthChecks();  
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EmployeeTracingDbContext>();
    await db.Database.MigrateAsync();         
    
} 
using (var scope = app.Services.CreateScope())
{ 
    var seeder = scope.ServiceProvider.GetRequiredService<IIdentityService>();
    await seeder.SeedAdminAsync(scope.ServiceProvider);
}



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapHealthChecks("/health"); 
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Account}/{action=LoginUser}/{id?}")
    .WithStaticAssets();


app.Run();