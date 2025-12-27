using FinalProject.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Application.UserServices.Queries
{
    public interface IlogInUser
    {
        public ResultDto login(UserDto user);
    }
}
