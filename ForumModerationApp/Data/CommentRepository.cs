using ForumModerationApp.Models;
using System.Collections.Generic;

namespace ForumModerationApp.Data
{
    public static class CommentRepository
    {
        public static List<Comment> Comments { get; set; } = new List<Comment>(); //1 obsht spisuk a ne s private

        public static List<ForumUser> Users { get; set; } = new List<ForumUser>
        {
            new ForumUser { Id = 1, Username = "admin", IsActive = true, IsAdmin = true, IsModerator = false },
            new ForumUser { Id = 2, Username = "moderator1", IsActive = true, IsAdmin = false, IsModerator = true },
            new ForumUser { Id = 3, Username = "user1", IsActive = true, IsAdmin = false, IsModerator = false },
            new ForumUser { Id = 4, Username = "user2", IsActive = true, IsAdmin = false, IsModerator = false }
        };
    }
}



//spisuk i promqna ot moderator 