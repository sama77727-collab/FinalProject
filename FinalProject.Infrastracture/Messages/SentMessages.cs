using FinalProject.Application.Common;
using FinalProject.Application.MessageServices.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture.Messages
{
    public class SentMessages : ISentMessages
    {
        Context _context;

        public SentMessages(Context context)
        {
            _context = context;
        }

        public List<MessageDto> sent(string userid)
        {
        var listMessages=_context.Messages.Where(x=>x.SenderId==userid && x.IsRemoved==false)
                .Select(x=>new MessageDto
                {
                    MessageId = x.MessageId,
                    Subject = x.Subject,
                    Body = x.Body,
                    Date = x.Date,
                    ReceiverName = x.Receiver.FullName,
                    ReceiverUserName = x.Receiver.UserName,
                    SenderName = x.Sender.FullName,
                    SenderUserName = x.Sender.UserName,
                    IsRemoved =x.IsRemoved
                }) .ToList();

            return listMessages;
        }
    }
}
