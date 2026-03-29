using Microsoft.AspNetCore.Mvc;
using ForumModerationApp.Data;
using System.Linq;

namespace ForumModerationApp.Controllers
{
    public class ModeratorController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var flaggedComments = CommentRepository.Comments
                .Where(c => c.IsFlagged && !c.IsApproved)
                .ToList();

            return View(flaggedComments);
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            var comment = CommentRepository.Comments.FirstOrDefault(c => c.Id == id);

            if (comment != null)
            {
                comment.IsApproved = true;
                comment.IsFlagged = false;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Reject(int id) ////otkazvane na komentarite, kato pri otkazvane gi premakhvame ot spisuka.
        {
            var comment = CommentRepository.Comments.FirstOrDefault(c => c.Id == id);

            if (comment != null)
            {
                CommentRepository.Comments.Remove(comment);
            }

            return RedirectToAction("Index");
        }
    }
}


//stupki da vzemem komentarite s index() i da gi pokazhem na moderatora, posle da imame post metodove za odobryavane i otkazvane na komentarite, kato pri odobryavane promenqme statusa im na odobreni, a pri otkazvane gi premakhvame ot spisuka.