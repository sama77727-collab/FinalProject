using FinalProject.Application.Common;
using FinalProject.Application.UserServices.Commands;
using FinalProject.Domain;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture.Users
{
    public class EditUser : IEditUser
    {
        UserManager<AppUser> _userManager;

        public EditUser(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        ResultDto IEditUser.EditUser(UserDto user)
        {
            AppUser newUser=new AppUser()
            {
                FullName= user.UserName
            };
          var result=_userManager.UpdateAsync(newUser).Result;

            ResultDto res = new ResultDto();

            if(result.Succeeded)
            {
                res.State = true;
                res.Comment = "باموفقیت ویرایش پروفایل انجام شد";
            }
            else
            {
                res.State = false;
                res.Comment = "ویرایش انجام نشد";
                string str = "";
                foreach (var item in result.Errors.ToList())
                {
                    str += item.Description + "";
                }
                res.Errors = str;
            }
            return res;
        }
    }
}
