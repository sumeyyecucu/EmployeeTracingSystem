using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Domain.Entities;

public class LeaveEntity : BaseEntity
{
    public LeaveType? LeaveType { get; private set; }
    [Column(TypeName = "date")]
    public DateTime StartDate { get;private set; }
    [Column(TypeName = "date")]
    public DateTime EndDate { get;private set; }
    public string? AddressDuringLeave { get;private set; } 
    public int DayCount { get;private set; } 
    public ApprovalState ApprovalState { get;private set; } 
    public string? Description { get;private set; }
    public Guid EmployeeId { get; set; }
    public EmployeeEntity Employee { get; set; }

    private LeaveEntity(
        Guid id,
        LeaveType? leaveType,
        DateTime startDate, 
        DateTime endDate,
        int dayCount,
        string? addressDuringLeave, 
        ApprovalState approvalState, 
        string? description,
        Guid employeeId)
    {
        Id = id;
        LeaveType = leaveType;
        StartDate = startDate;
        EndDate = endDate;
        AddressDuringLeave = addressDuringLeave;
        DayCount = dayCount;
        ApprovalState = approvalState;
        Description = description;
        EmployeeId = employeeId;
        
    }
    public static LeaveEntity Create(Guid id,LeaveType? leaveType, DateTime startDate, DateTime endDate,
       int dayCount, string addressDuringLeave, string? description, Guid employeeId)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("End date cannot be before start date");
        }
        return new LeaveEntity(id,leaveType,startDate,endDate,dayCount,addressDuringLeave,ApprovalState.Waiting,description,employeeId);
    }

    public void SetApprovalState(ApprovalState approvalState)
    {
        ApprovalState = approvalState;
    }

   
}

public enum ApprovalState
{
    [Display(Name = "Bekliyor")]
    Waiting,
    [Display(Name = "Onaylandı")]
    Approved,
    [Display(Name = "Reddedildi")]
    Denied
}
    
