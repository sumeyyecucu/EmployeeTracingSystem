using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
