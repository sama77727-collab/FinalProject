using FinalProject.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Application.MessageServices.Queries
{
    public interface ISentMessages
    {
        public List<MessageDto> sent(string userid);
    }
}
