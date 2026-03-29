using System;

namespace ForumModerationApp.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string Content { get; set; }

        public DateTime CreatedOn { get; set; }

        public bool IsFlagged { get; set; }

        public bool IsApproved { get; set; }

        public string PredictionLabel { get; set; }

        public float Score { get; set; }

        public string Username { get; set; }
    }
}