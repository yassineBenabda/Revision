using System;

namespace Revision.Models
{
    public class Flashcard
    {
        public int FlashcardId { get; set; }

        public string Front { get; set; }

        public string Back { get; set; }

        public int SubjectId { get; set; }

        public DateTime CreatedAt { get; set; }

        public Subject Subject { get; set; }
    }
}