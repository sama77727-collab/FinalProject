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
    
    public class logoutUser : IlogoutUser
    {
    
        SignInManager<AppUser> _signInManager;

        public logoutUser(SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public void logOut()
        {
            _signInManager.SignOutAsync();
        }
    }
}
