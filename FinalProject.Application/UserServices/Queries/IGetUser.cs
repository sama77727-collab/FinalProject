using FinalProject.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Application.UserServices.Queries
{
    public interface IGetUser
    {
        public UserDto getById(string id);
        public List<UserDto> search(string txt);
        public List<UserDto> getAll();
        
        
    }
}
