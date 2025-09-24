using EmailApp.Context;
using Microsoft.AspNetCore.Mvc;

namespace EmailApp.ViewComponents
{
    public class MainLayoutSidebarComponent(AppDbContext _context) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {

            var user = _context.Users.FirstOrDefault(x => x.UserName == User.Identity.Name);

            ViewBag.UnreadMessagesCount = _context.Messages
                .Count(x => x.ReceiverId == user.Id && x.IsRead == false && x.IsTrash == false);
            
            return View();
        }
    }
}
