using System.Security.Claims;
using EmployeeTracing.Application.Features.Commands.Account.ChangePassword;
using EmployeeTracing.Application.Features.Commands.Account.LoginUser;
using EmployeeTracing.Application.Features.Commands.Account.Logout;
using EmployeeTracing.Application.Features.Commands.Account.RefreshTokenLogin;
using EmployeeTracing.Application.Features.Queries.AppUser.GetUserById;
using EmployeeTracing.MVC.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.Controllers;

public class AccountController : Controller
{
    private readonly IMediator _mediator;

    public AccountController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult LoginUser()
    {
        return View(); 
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> LoginUser(LoginUserCommandRequest model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _mediator.Send(model);

        if (result.IsSuccess)
        {
           
            return RedirectToAction("Index", "Dashboard");
        }
        ModelState.AddModelError("", result.Message ?? "Geçersiz kullanıcı adı veya şifre.");
        return View(model);
    }

    
    
    [HttpGet("[action]")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshTokenLogin(RefreshTokenLoginCommandRequest request)
    {
        RefreshTokenLoginCommandResponse response = await _mediator.Send(request);
        return Ok(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> Profile([FromQuery] GetUserByIdQueryRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        request.Id = userId;
        var response = await  _mediator.Send(request);
        return View(response);
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordVm model)
    {
        if (!ModelState.IsValid)
        {
            TempData["OpenPwd"] = "1";
            return RedirectToAction("Profile");
        }
        var userId= User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var request = new ChangePasswordCommandRequest
        {
            UserId = userId,
            OldPassword = model.OldPassword,
            NewPassword = model.NewPassword
        };
        var response = await  _mediator.Send(request);
        TempData["OpenPwd"] = "1"; // panel açık kalsın
        if (!response.Success)
        {
            response.Message = "Şifre değiştirilemedi!";
            TempData["PwdError"] = response.Message;
            return RedirectToAction("Profile");
        }

        TempData["PwdSuccess"] = "Şifreniz güncellendi.";
        return RedirectToAction("Profile");
        
    }
    [HttpPost("[action]")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout( )
    {
        await _mediator.Send(new LogoutCommandRequest());
        return RedirectToAction("LoginUser", "Account");

        
    }
    
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }


}