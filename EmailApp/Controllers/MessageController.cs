using EmailApp.Context;
using EmailApp.Entities;
using EmailApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace EmailApp.Controllers
{
    [Authorize]
    public class MessageController(AppDbContext _context, UserManager<AppUser> _userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = _context.Messages.Include(x => x.Sender).Where(x => x.ReceiverId == user.Id && x.IsTrash == false && x.IsDraft == false).ToList();
            return View(messages);
        }

        public IActionResult MessageDetail(int id)
        {
            var message = _context.Messages.Include(x => x.Sender).FirstOrDefault(x => x.MessageId == id);
            return View(message);
        }

        public IActionResult SendMessage()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(SendMessageViewModel model)
        {
            var sender = await _userManager.FindByNameAsync(User.Identity.Name);
            var receiver = await _userManager.FindByEmailAsync(model.ReceiverEmail);

            var message = new Message
            {
                Body = model.Body,
                Subject = model.Subject,
                ReceiverId = receiver.Id,
                SenderId = sender.Id,
                SendDate = DateTime.Now,
                IsImportant = false,
                IsRead = false,
                IsDraft = false
            };

            _context.Messages.Add(message);
            _context.SaveChanges();
            return RedirectToAction("SentMessages");
        }


        public async Task<IActionResult> SentMessages()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = _context.Messages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id && x.IsTrash == false && x.IsDraft == false).ToList();
            return View(messages);
        }


        [HttpPost]
        public IActionResult ToggleImportant(int messageId)
        {
            var message = _context.Messages.Find(messageId);
            if (message != null)
            {
                message.IsImportant = !message.IsImportant;
                _context.SaveChanges();
            }
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleImportant2(int messageId)
        {
            var message = _context.Messages.Find(messageId);
            if (message != null)
            {
                message.IsImportant = !message.IsImportant;
                _context.SaveChanges();
            }
            _context.SaveChanges();
            return RedirectToAction("SentMessages");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromImportant(int messageId)
        {
            //bu kod yıldızlı mesajlar sayfasındayken mesajı oradan çıkartmak için içi dolu yıldıza tıklandığında
            //mesajı yıldızlı mesajlar sayfasından kaldırmak için yazılmıştır.
            var message = await _context.Messages.FindAsync(messageId);
            if (message != null)
            {
                message.IsImportant = false;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("ImportantListForInbox");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromImportant2(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message != null)
            {
                message.IsImportant = false;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("ImportantListForSent");
        }

        public async Task<IActionResult> ImportantListForInbox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.Messages.Include(x => x.Sender).Where(x => x.IsImportant == true && x.ReceiverId == user.Id && x.IsTrash == false).ToListAsync();
            return View(messages);
        }


        public async Task<IActionResult> ImportantListForSent()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.Messages.Include(x => x.Receiver).Where(x => x.IsImportant == true && x.SenderId == user.Id && x.IsTrash == false).ToListAsync();
            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> MoveToTrashFromIndex(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            message.IsTrash = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> MoveToTrashFromSent(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            message.IsTrash = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("SentMessages");
        }

        public async Task<IActionResult> TrashBox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.Messages.Include(x => x.Sender).Where(x => (x.ReceiverId == user.Id || x.SenderId == user.Id) && x.IsTrash == true).ToListAsync();
            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> RestoreMessage(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            message.IsTrash = false;
            await _context.SaveChangesAsync();
            return RedirectToAction("TrashBox");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message != null)
            {
                _context.Messages.Remove(message);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("TrashBox");
        }

        public async Task<IActionResult> SaveToDraft()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveToDraft(SendMessageViewModel model1)
        {
            var sender = await _userManager.FindByNameAsync(User.Identity.Name);
            var receiver = await _userManager.FindByEmailAsync(model1.ReceiverEmail);

            var message1 = new Message
            {
                Body = model1.Body,
                Subject = model1.Subject,
                ReceiverId = receiver.Id,
                SenderId = sender.Id,
                SendDate = DateTime.Now,
                IsImportant = false,
                IsRead = false,
                IsDraft = true
            };

            _context.Messages.Add(message1);
            _context.SaveChanges();
            return RedirectToAction("DraftBox");
        }

        public async Task<IActionResult> DraftBox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.Messages.Include(x => x.Receiver).Where(x => x.IsDraft == true && x.SenderId == user.Id && x.IsTrash == false).ToListAsync();
            return View(messages);
        }

        [HttpPost]
        public IActionResult ToggleRead(int messageId)
        {
            var message = _context.Messages.Find(messageId);
            if (message != null)
            {
                message.IsRead = !message.IsRead;
                _context.SaveChanges();
            }
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> UnreadMessages()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.Messages.Include(x => x.Sender).Where(x => x.IsRead == false && x.ReceiverId == user.Id && x.IsTrash == false).ToListAsync();
            return View(messages);
        }

        public async Task<IActionResult> ReadMessages()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.Messages.Include(x => x.Sender).Where(x => x.IsRead == true && x.ReceiverId == user.Id && x.IsTrash == false).ToListAsync();
            return View(messages);
        }

    }
   
}
