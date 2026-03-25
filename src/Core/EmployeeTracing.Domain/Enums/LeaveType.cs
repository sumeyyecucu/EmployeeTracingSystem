using System.ComponentModel.DataAnnotations;

namespace EmployeeTracing.Domain.Enums;

public enum LeaveType
{
    [Display(Name ="Yıllık İzin")]
    Annual,         // Yıllık izin
    [Display(Name ="Hastalık izni")]
    Sick,           // Hastalık izni
    [Display(Name ="Doğum izni")]
    Maternity,      // Doğum izni (anne)
    [Display(Name ="Babalık izni")]
    Paternity,      // Babalık izni
    [Display(Name ="Ücretsiz izin")]
    Unpaid,         // Ücretsiz izin
    [Display(Name ="Eğitim izni")]
    Study,          // Eğitim izni
    [Display(Name ="Ölüm/mazeret izni")]
    Bereavement,    // Ölüm/mazeret izni
    [Display(Name ="Evlilik izni")]
    Marriage,       // Evlilik izni
    [Display(Name ="Resmi tatil")]
    PublicHoliday,  // Resmi tatil
    
    
}