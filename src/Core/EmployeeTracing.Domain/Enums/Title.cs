using System.ComponentModel.DataAnnotations;

namespace EmployeeTracing.Domain.Enums;

public enum Title
{
    [Display(Name ="Stajyer")]
    Intern,
    [Display(Name ="Junior Geliştirici")]
    JuniorDeveloper,
    [Display(Name ="Senior Geliştirici")]
    SeniorDeveloper,
    [Display(Name ="Takım Lideri")]
    TeamLeader,
    [Display(Name ="Ürün Yöneticisi")]
    ProductManager,
    [Display(Name ="Yönetici")]
    Manager,
    [Display(Name ="Co-Founder")]
    Co_Founder,
    CEO
    
}