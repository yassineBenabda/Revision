
using System;

namespace Revision.Models
{
    public class QuizAttempt
    {
        public int AttemptId { get; set; }

        public int StudentId { get; set; }

        public int QuizId { get; set; }

        public decimal Score { get; set; }

        public int TotalQuestions { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public string Status { get; set; }

        public const string InProgress = "InProgress";
        public const string Submitted = "Submitted";

        public Quiz Quiz { get; set; }
    }
}
