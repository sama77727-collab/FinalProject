using FinalProject.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Application.MessageServices.Commands
{
    public interface ISendMessage
    {
        public ResultDto send(MessageDto message);
    }
}
