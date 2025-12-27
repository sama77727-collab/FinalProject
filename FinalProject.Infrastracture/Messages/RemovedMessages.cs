using FinalProject.Application.Common;
using FinalProject.Application.MessageServices.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture.Messages
{
    public class RemovedMessages : IRemovedMessages
    {
        Context _context;

        public RemovedMessages(Context context)
        {
            _context = context;
        }

        public List<MessageDto> removedList(string userid)
        {
            var listMessages = _context.Messages.Where(x => x.ReceiverId == userid || x.SenderId == userid && x.IsRemoved == true)
             .Select(x => new MessageDto
             {
                 MessageId = x.MessageId,
                 Subject = x.Subject,
                 Body = x.Body,
                 Date = x.Date,
                 ReceiverName = x.Receiver.FullName,
                 SenderName = x.Sender.FullName,
                 IsRemoved = x.IsRemoved
             }).ToList();

            return listMessages;


              
        }
    }
}
