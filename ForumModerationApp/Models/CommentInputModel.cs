using System.ComponentModel.DataAnnotations;

namespace ForumModerationApp.Models
{
    public class CommentInputModel
    {
        [Required(ErrorMessage = "Моля, въведете потребителско име.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Моля, въведете коментар.")]
        [StringLength(500, ErrorMessage = "Коментарът не може да е по-дълъг от 500 символа.")]
        public string Content { get; set; }
    }
}