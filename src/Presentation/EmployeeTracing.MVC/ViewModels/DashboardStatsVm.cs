namespace EmployeeTracing.MVC.ViewModels;

public class DashboardStatsVm
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int TotalDepartments { get; set; }
    public int OnLeaveToday { get; set; }
    public int TotalUsedInventories { get; set; }
    public int TotalInventories { get; set; }
}