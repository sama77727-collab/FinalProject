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
    
    public class GetUser : IGetUser
    {
        UserManager<AppUser> _userManager;

        public GetUser(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public List<UserDto> getAll()
        {
            List<UserDto> list = _userManager.Users

                 .Select(x => new UserDto
                 {
                     Id = x.Id,
                     FullName = x.FullName,
                     UserName = x.UserName

                }).ToList();

            return list;


        }

        public UserDto getById(string id)
        {
          var user=  _userManager.Users.FirstOrDefault (x => x.Id == id);

            UserDto user1 = new UserDto
            {
                FullName = user.FullName,
                UserName = user.UserName,
                Id=user.Id
            };
            return user1;
        }

        public List<UserDto> search(string txt)
        {
           List<UserDto>list= _userManager.Users
                .Where(x=> x.FullName.Contains(txt) || x.UserName.Contains(txt)|| x.Email.Contains(txt) || x.PhoneNumber.Contains(txt) )
                .Select(x=>new UserDto
                {
                    Id=x.Id,
                    FullName=x.FullName,
                    UserName=x.UserName

                }).ToList();

            return list;
        }
    }
}
