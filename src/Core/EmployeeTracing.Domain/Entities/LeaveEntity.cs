using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Domain.Entities;

public class LeaveEntity : BaseEntity
{
    public LeaveType? LeaveType { get; private set; }
    public DateTime StartDate { get;private set; }
    public DateTime EndDate { get;private set; }
    public string? AddressDuringLeave { get;private set; } 
    public int DayCount { get;private set; } 
    public ApprovalState ApprovalState { get;private set; } 
    public string? Description { get;private set; }

    private LeaveEntity(
        LeaveType? leaveType,
        DateTime startDate, 
        DateTime endDate,
        string? addressDuringLeave, 
        ApprovalState approvalState, 
        string? description)
    {
        LeaveType = leaveType;
        StartDate = startDate;
        EndDate = endDate;
        AddressDuringLeave = addressDuringLeave;
        DayCount =CalculateDayCount(startDate, endDate);
        ApprovalState = approvalState;
        Description = description;
        
    }
    public static LeaveEntity Create(LeaveType? leaveType, DateTime startDate, DateTime endDate,
        string addressDuringLeave, ApprovalState approvalState, string? description)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("End date cannot be before start date");
        }
        return new LeaveEntity(leaveType,startDate,endDate,addressDuringLeave,ApprovalState.Waiting,description);
    }

    private static int CalculateDayCount(DateTime startDate, DateTime endDate)
    {
        return endDate.Subtract(startDate).Days + 1;
    }
}

public enum ApprovalState
{
    Waiting,
    Approved,
    Denied
}
    
