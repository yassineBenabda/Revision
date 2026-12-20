
namespace Revision.Models
{
    public class StudentAnswer
    {
        public int AnswerId { get; set; }

        public int AttemptId { get; set; }

        public int QuestionId { get; set; }

        public string SelectedAnswer { get; set; }

        public bool IsCorrect { get; set; }
    }
}
