using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Project
{
     class Category
    {

        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }

        // Relation One-to-Many with TaskItem

        public virtual ICollection<TaskItem> TaskItems { get; set; }

    }
}
