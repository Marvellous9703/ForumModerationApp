using Microsoft.AspNetCore.Mvc;
using ForumModerationApp.Data;
using System.Linq;

namespace ForumModerationApp.Controllers
{
    public class AdminController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var users = CommentRepository.Users.Where(u => !u.IsAdmin).ToList();
            return View(users);
        }

        [HttpPost]
        public IActionResult ToggleModerator(int id) //dava i maha moderatorski prava 
        {
            var user = CommentRepository.Users.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                user.IsModerator = !user.IsModerator;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleActive(int id) //activira i deaktivira profila 
        {
            var user = CommentRepository.Users.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                user.IsActive = !user.IsActive;
            }

            return RedirectToAction("Index");
        }
    }
}