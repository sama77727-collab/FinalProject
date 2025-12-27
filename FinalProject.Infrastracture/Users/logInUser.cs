using FinalProject.Application.Common;
using FinalProject.Application.UserServices.Queries;
using FinalProject.Domain;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture.Users
{
    public class logInUser : IlogInUser
    {
        UserManager<AppUser> _userManager;
        SignInManager<AppUser> _signInManager;
        public logInUser(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public ResultDto login(UserDto user)
        {
          var user1= _userManager.FindByNameAsync(user.UserName).Result;

            if (user1 == null)
            {
                return new ResultDto() { State = false, Comment = "کاربریافت نشد" };
            }
          var result=_signInManager.PasswordSignInAsync(user1,user.Password,user.RemmemberMe,true).Result;

            ResultDto res=new ResultDto();

            if (result.Succeeded)
            {
                res.State = true;
                res.Comment = "ورودباموفقیت انجام شد";
            }
            else
            {
                res.State = false;
                res.Comment = "دوباره تلاش کنید";
            }
            return res;
        }
        
    }
}
