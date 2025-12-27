using FinalProject.Application.Common;
using FinalProject.Application.MessageServices.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture.Messages
{
    public class GetMessage : IGetMessage
    {
        Context _context;

        public GetMessage(Context context)
        {
            _context = context;
        }

        public MessageDto Get(long id)
        {
            var msg = _context.Messages
                .Include(m => m.Receiver)
                .Include(m => m.Sender)
                .Single(x => x.MessageId == id);
               
            MessageDto message = new MessageDto()
            {
                MessageId = msg.MessageId,
                Subject = msg.Subject,
                Body = msg.Body,
                Date = msg.Date,
                IsRemoved = msg.IsRemoved,
                ReceiverId=msg.ReceiverId,
                ReceiverName = msg.Receiver.FullName,
                ReceiverUserName=msg.Receiver.UserName,

                SenderId=msg.Sender.Id,
                SenderName=msg.Sender.FullName,
                SenderUserName=msg.Sender.UserName
            }; 

            return message;
                
             
        }
    }
}
