using FinalProject.Application.Common;
using FinalProject.Application.MessageServices.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture.Messages
{
    public class RemoveMessage : IRemoveMessage
    {
        Context _context;

        public RemoveMessage(Context context)
        {
            _context = context;
        }

        public ResultDto Delete(long Id)
        {
            var message = _context.Messages.Find(Id);
            message.IsRemoved = true;

            _context.Update(message);
            int num = _context.SaveChanges();

            ResultDto result = new ResultDto();
            if (num > 0)
            {
                result.State = true;
                result.Comment = "باموفقیت حذف شد";
            }
            else
            {
                result.State = false;
                result.Comment = "حذف نشد";
            }
            return result;
        }
    }
}
