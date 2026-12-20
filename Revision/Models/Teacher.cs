
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Revision.Models
{
    [Table("Teachers")]
    public class Teacher : User
    {
        [Key]
        public int TeacherId { get; set; }

        [Required]
        public int UserId { get; set; }

        [StringLength(100)]
        public string Speciality { get; set; }
    }
}
