using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Entity_Project
{
    public partial class ShowItemForm : UserControl
    {
        public ShowItemForm()
        {
            InitializeComponent();
            dataGridViewShow.CellFormatting += DataGridView1_CellFormatting;
            // DisplayTaskItem();
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewShow.Columns[e.ColumnIndex].Name == "DueDate" && e.Value != null)
            {
                if (DateTime.TryParse(e.Value.ToString(), out DateTime dueDate))
                {
                    if (dueDate.Date < DateTime.Now.Date) // overdue
                    {
                        dataGridViewShow.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.IndianRed;
                        dataGridViewShow.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        // reset to default if not overdue
                        dataGridViewShow.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                        dataGridViewShow.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }
        void DisplayTaskItem()
        {
            var db = Global.DbContext;

            // Load tasks from database
            var tasks = db.TaskItems.Where(t => t.UserId == Global.CurrentUserId)
                .Select(t => new
                {
                    //t.Id,
                    t.Title,
                    t.Description,
                    t.Priority,
                    t.Status,
                    t.DueDate,
                    CategoryName = t.Category.Name // Include category name
                }).ToList();
            // Bind to DataGridView

            dataGridViewShow.DataSource = tasks;



            



            // Reset styles first
            foreach (DataGridViewRow row in dataGridViewShow.Rows)
            {
                if (row.IsNewRow) continue;

                row.DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = dataGridViewShow.DefaultCellStyle.BackColor,
                    ForeColor = dataGridViewShow.DefaultCellStyle.ForeColor
                };
            }



        }

        private void ShowItemForm_Load(object sender, EventArgs e)
        {
            BackColor = Color.AntiqueWhite;

            DisplayTaskItem();
        }

        //private void buttonShow_Click(object sender, EventArgs e)
        //{
        //    var id = Convert.ToInt32(textBoxShowItem.Text);

        //    var db = Global.DbContext;

        //    var Item = db.TaskItems.Where(t => t.Id == id);
        //    dataGridViewShow.DataSource = Global.FormatTaskItems(Item);

        //    using (Home home = new Home())
        //    {
        //        home.Show();
        //    }

        //}

        private void button1_Click(object sender, EventArgs e)
        {
            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new Home());
        }

       
    }
}
