namespace EmployeeTracing.MVC.ViewModels;

public class EndpointGroupVm 
{
        public string Code { get; set; }            // = PermissionKey (tek code)
        public string Definition { get; set; }      // "Personel Ekle"
        public string ActionType { get; set; }      // Reading/Writing/Updating/Deleting (string)
        public List<string> HttpTypes { get; set; } // ["GET", "POST", ...]
}
