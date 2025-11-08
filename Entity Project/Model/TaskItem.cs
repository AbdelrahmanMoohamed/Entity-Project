using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Project
{
     class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title can't be more than 100 characters")]
        public string Title { get; set; }
        public string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }
        
        [Required]
        public string Priority { get; set; } // Low, Medium, High

        [Required]
        public StatusEnum Status { get; set; } // Pending, In Progress, Completed

        // Relation One-to-Many with TaskItem
        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        // Relation One-to-Many with Category
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
    }

    public enum StatusEnum
    {
        Pending = 1,
        InProgress = 2,
        Completed = 3
    }

}
