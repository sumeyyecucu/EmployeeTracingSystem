namespace EmployeeTracing.MVC.ViewModels;

public class MenuGroupVm
{
    public string Name { get; set; }        
    public List<EndpointGroupVm> Endpoints { get; set; } = new();
}