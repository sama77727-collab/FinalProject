using FinalProject.Application.Common;
using FinalProject.Application.UserServices.Commands;
using FinalProject.Application.UserServices.Queries;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Prezentation.Controllers
{
   
    public class AccountingController : Controller
    {
        IRegisterUser _registerUser;
        IlogInUser _logInUser;
        IlogoutUser _logoutUser;
        public AccountingController(IRegisterUser registerUser, IlogInUser logInUser, IlogoutUser logoutUser)
        {
            _registerUser = registerUser;
            _logInUser = logInUser;
            _logoutUser = logoutUser;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(UserDto user)
        {
           
          var result= _registerUser.CreateUser(user);

            TempData["Message"] = result.Comment;
            if (result.State == true)
            {
             return RedirectToAction("Index", "Home");

            }
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
           
            return View();
        }
        [HttpPost]
        public IActionResult Login(UserDto user)
        {
           var result= _logInUser.login(user);
            TempData["Message"] = result.Comment;
            if (result.State == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        public IActionResult Logout()
        {
            _logoutUser.logOut();
            return RedirectToAction("Login");
        }
    }

}
