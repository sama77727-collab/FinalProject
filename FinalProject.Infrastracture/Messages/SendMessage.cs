using FinalProject.Application.Common;
using FinalProject.Application.MessageServices.Commands;
using FinalProject.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture.Messages
{
    
    public class SendMessage : ISendMessage
    {
        Context _context;

        public SendMessage(Context context)
        {
            _context = context;
        }

        public ResultDto send(MessageDto message)
        {
            Message message1 = new Message()
            {
                Subject = message.Subject,
                Body = message.Body,
                Date = message.Date,
                ReceiverId = message.ReceiverId,
                SenderId = message.SenderId,
                IsRemoved = message.IsRemoved,
            };

            _context.Messages.Add(message1);
            int num=_context.SaveChanges(); 

            ResultDto result=new ResultDto();

            if (num > 0)
            {
                result.State = true;
                result.Comment = "باموفقیت ثبت شد";
            }
            else
            {
                result.State = false;
                result.Comment = " ثبت نشد";
            }

            return result;

        }
    }
}
