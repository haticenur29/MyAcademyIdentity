using EmailApp.Context;
using EmailApp.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmailApp.ViewComponents
{
    public class MainLayoutRightNavbarComponent(AppDbContext _context): ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var user = _context.Users.FirstOrDefault(x => x.UserName == User.Identity.Name);

            ViewBag.UnreadMessagesCount = _context.Messages
                .Count(x => x.ReceiverId == user.Id && x.IsRead == false && x.IsTrash == false);

            var messages = _context.Messages
                .Where(x => x.ReceiverId == user.Id && x.IsRead == false && x.IsTrash == false)
                .OrderByDescending(x => x.SendDate)
                .Take(3)
                .ToList();

            return View(messages);

        }
    }
}
