
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Revision.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        // Foreign key
        public int TeacherId { get; set; }

        // Navigation property
        public Teacher Teacher { get; set; }
    }
}

