using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Domain
{
    public class AppUser:IdentityUser
    {
      
        public string FullName { get; set; }
      
       


        public List<Message> ReceivedMessages { get; set; }
        public List<Message> SentMessages { get; set; }
    }
}
