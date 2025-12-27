using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Domain
{
   public class Message
    {
        public long MessageId { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Date { get; set; }
        public string ReceiverId { get; set; }
        public string SenderId { get; set; }
        public bool IsRemoved {  get; set; }


        public AppUser Sender { get; set; }
        public AppUser Receiver { get; set; }
    }
}
