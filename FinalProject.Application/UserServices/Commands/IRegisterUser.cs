using FinalProject.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Application.UserServices.Commands
{
    public interface IRegisterUser
    {
        public ResultDto CreateUser(UserDto user);
    }
}
