using FinalProject.Application.Common;
using FinalProject.Application.MessageServices.Commands;
using FinalProject.Application.MessageServices.Queries;
using FinalProject.Application.UserServices.Queries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace FinalProject.Prezentation.Controllers
{
    public class MessageController : Controller
    {
        IReceivedMessages _received;
        ISentMessages _sent;
        ISendMessage _sendMessage;
        IGetUser _getUser;
        IGetMessage _getMessage;
        IRemovedMessages _removedMessages;
        IRemoveMessage _removeMessage;
        IRestoreMessage _restoreMessage;
        public MessageController(IReceivedMessages received, ISentMessages sent, IGetUser getUser, ISendMessage sendMessage, IGetMessage getMessage, IRemovedMessages removedMessages, IRemoveMessage removeMessage, IRestoreMessage restoreMessage)
        {
            _received = received;
            _sent = sent;
            _getUser = getUser;
            _sendMessage = sendMessage;
            _getMessage = getMessage;
            _removedMessages = removedMessages;
            _removeMessage = removeMessage;
            _restoreMessage = restoreMessage;
        }

        public IActionResult inbox()
        {
            ClaimsPrincipal currentuser = User;
           var id= currentuser.FindFirst(ClaimTypes.NameIdentifier).Value;
           var listInbox=_received.inbox(id);

            return View(listInbox);
        }

        public IActionResult Sent()
        {
            ClaimsPrincipal currentuser = User;
           var id= currentuser.FindFirst(ClaimTypes.NameIdentifier).Value;
            var listSent=_sent.sent(id);

            return View(listSent);
        }
        public IActionResult Compose()
        {
            var userAll= _getUser.getAll();
            
           List<SelectListItem> userList=new List<SelectListItem>();
            foreach (var item in userAll)
            {
                userList.Add(new SelectListItem { Text = item.FullName +""+ item.UserName, Value = item.Id });
            }
          
            return View(userList);
          
        }
        [HttpPost]
        public IActionResult Compose(MessageDto message)
        {
            message.Date = DateTime.Now.ToString();

            ClaimsPrincipal currentUser = User;
            var id= currentUser.FindFirst(ClaimTypes.NameIdentifier).Value;
            message.SenderId = id;
           var result = _sendMessage.send(message);
            if (result.State == true) 
            {
                return RedirectToAction("Sent");
            }
            return View();
        }

        public IActionResult SingleMail(long idMsg)
        {
          var msg=_getMessage.Get(idMsg);

            return View(msg);
        }
        public IActionResult Trash()
        {
            ClaimsPrincipal currentUser = User;
           var id= currentUser.FindFirst(ClaimTypes.NameIdentifier).Value;

            var removeList = _removedMessages.removedList(id);

            return View(removeList);
        }
        public IActionResult RemoveMessage(long idMsg)
        {
           
           var result= _removeMessage.Delete(idMsg);
            if(result.State==true)
            return RedirectToAction("Trash");
            return RedirectToAction("SingleMail",idMsg);
        }
        public IActionResult RestoreMessage(long idMsg)
        {
           var restore = _restoreMessage.restore(idMsg);
            if (restore.State == true)
                return RedirectToAction("Trash");
            return RedirectToAction("SingleMail",idMsg);
        }
    }
}
