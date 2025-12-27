using FinalProject.Application.Common;
using FinalProject.Application.MessageServices.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture.Messages
{
    public class RestoreMessage : IRestoreMessage
    {
        Context _context;

        public RestoreMessage(Context context)
        {
            _context = context;
        }

        public ResultDto restore(long Id)
        {
          var message=_context.Messages.Find(Id);
            message.IsRemoved = false;

            _context.Update(message);

           int num=_context.SaveChanges();

            ResultDto result = new ResultDto();
            if (num > 0)
            {
                result.State = true;
                result.Comment = "باموفقیت بازیابی شد";
            }
            else
            {
                result.State = false;
                result.Comment = "بازیابی نشد";
            }
            return result;
        }
    }
}
