
using System;

namespace Revision.Models
{
    public class Quiz
    {
        public int QuizId { get; set; }

        public string Title { get; set; }

        public int SubjectId { get; set; }

        public int DurationMinutes { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        // Associated subject
        public Subject Subject { get; set; }

        // Display subject name in DataGridView
        public string SubjectName
        {
            get
            {
                return Subject != null ? Subject.Name : "";
            }
        }

        // Quiz status constants
        public const string Draft = "Draft";
        public const string Published = "Published";
    }
}
