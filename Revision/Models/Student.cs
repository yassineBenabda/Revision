
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Revision.Models
{
    [Table("Students")]
    public class Student : User
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public int UserId { get; set; }

        [StringLength(50)]
        public string ClassName { get; set; }
    }
}
