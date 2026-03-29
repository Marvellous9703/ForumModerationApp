namespace ForumModerationApp.Models
{
    public class ForumUser
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public bool IsActive { get; set; }

        public bool IsModerator { get; set; }

        public bool IsAdmin { get; set; }
    }
}