using Microsoft.ML.Data;

namespace ForumModerationApp.Models
{
    public class ModerationPredictionOutput
    {
        [ColumnName("PredictedLabel")]
        public bool IsToxic { get; set; }

        public float Probability { get; set; }

        public float Score { get; set; }
    }
}