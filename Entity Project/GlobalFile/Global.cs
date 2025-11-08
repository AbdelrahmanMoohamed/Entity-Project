using Entity_Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Entity_Project
{
     static class Global
    {
        
        public static AppDbContext DbContext = new AppDbContext();

        public static object FormatTaskItems(IEnumerable<TaskItem> query)
        {
            return query.Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                t.Priority,
                t.Status,
                t.DueDate,
                
            }).ToList();
        }

        public static int CurrentUserId = 4;
    }
}
