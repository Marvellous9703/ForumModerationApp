using Microsoft.AspNetCore.Mvc;
using ForumModerationApp.Models;
using ForumModerationApp.Services;
using ForumModerationApp.Data;
using System;
using System.Linq;

namespace ForumModerationApp.Controllers
{
    public class ForumController : Controller
    {
        private readonly ModerationModelService moderationModelService;

        public ForumController(ModerationModelService moderationModelService)
        {
            this.moderationModelService = moderationModelService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Comments = CommentRepository.Comments.FindAll(c => c.IsApproved); //vzimame samo odobrenite komentari, za da gi pokazhem na vsichki potrebiteli, a ne i tezi koito sa oznacheni za proverka ot moderatorite.
            ViewBag.Users = CommentRepository.Users.FindAll(u => !u.IsAdmin); //vzimame samo neadmin korishtite, za da gi pokazhem vuv formata za dobavqne na komentar, za da moje moderatorite i adminite da ne se izbirat kato potrebiteli koito da dobavqt komentari.
            return View();
        }

        [HttpPost]
        public IActionResult Index(CommentInputModel model)
        {
            ViewBag.Comments = CommentRepository.Comments.FindAll(c => c.IsApproved);
            ViewBag.Users = CommentRepository.Users.FindAll(u => !u.IsAdmin);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = CommentRepository.Users.FirstOrDefault(u => u.Username == model.Username);

            if (user == null)
            {
                ModelState.AddModelError("Username", "Избраният потребител не съществува.");
                return View(model);
            }

            if (!user.IsActive) //ako potrebitelqt e deaktiviran, ne mu pozvolqvame da dobavq komentari
            {
                ModelState.AddModelError("Username", "Този профил е деактивиран и не може да публикува коментари.");
                return View(model);
            }

            var prediction = moderationModelService.Predict(model.Content);

            Comment comment = new Comment
            {
                Id = CommentRepository.Comments.Count + 1,
                Username = model.Username,
                Content = model.Content,
                CreatedOn = DateTime.Now,
                IsFlagged = prediction.IsToxic,
                IsApproved = !prediction.IsToxic,
                PredictionLabel = prediction.IsToxic ? "Toxic" : "Normal",
                Score = prediction.Score
            };

            CommentRepository.Comments.Add(comment);

            if (comment.IsFlagged)
            {
                TempData["Message"] = "Коментарът беше маркиран за проверка от модератор.";
            }
            else
            {
                TempData["Message"] = "Коментарът беше публикуван успешно.";
            }

            return RedirectToAction("Index");
        }
    }
}