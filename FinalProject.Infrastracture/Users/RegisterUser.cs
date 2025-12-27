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
    public class RegisterUser : IRegisterUser
    {
        UserManager<AppUser> _userManager;

        public RegisterUser(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public ResultDto CreateUser(UserDto user)
        {
            AppUser newUser= new AppUser()
            {
                //Id=Guid.NewGuid(),
                FullName = user.FullName,
                UserName= user.UserName
    
            };

          var result= _userManager.CreateAsync(newUser,user.Password).Result;

            ResultDto res = new ResultDto();

            if (result.Succeeded)
            {
                res.State = true;
                res.Comment = "باموفقیت ثبت نام شد";
            }
            else
            {
                res.State = false;
                res.Comment = "ثبت نام انجام نشد";
                string str = "";
                foreach (var item in result.Errors.ToList())
                {
                    str += item.Description+ "";
                }
                res.Errors = str;
    
                }
            return res;
            }
        }
    }

