using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Application.Common
{
    public class MessageDto
    {
        public long MessageId { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Date { get; set; }
        public string ReceiverId { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverUserName { get; set; }
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public string SenderUserName { get; set; }
        public bool IsRemoved { get; set; }
    }
}
