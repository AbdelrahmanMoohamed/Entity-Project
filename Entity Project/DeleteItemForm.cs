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
    public partial class DeleteItemForm : UserControl
    {
        public DeleteItemForm()
        {
            InitializeComponent();
            this.MinimumSize = new Size(800, 500);
        }


        private void DeleteItemForm_Load(object sender, EventArgs e)
        {
            BackColor = Color.AntiqueWhite;

            var db = Global.DbContext;

            dataGridViewDelete.CellFormatting += DataGridView1_CellFormatting;
            DisplayTaskItem();
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewDelete.Columns[e.ColumnIndex].Name == "DueDate" && e.Value != null)
            {
                if (DateTime.TryParse(e.Value.ToString(), out DateTime dueDate))
                {
                    if (dueDate.Date < DateTime.Now.Date) // overdue
                    {
                        dataGridViewDelete.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.IndianRed;
                        dataGridViewDelete.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        // reset to default if not overdue
                        dataGridViewDelete.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                        dataGridViewDelete.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }
        void DisplayTaskItem()
        {
            var db = Global.DbContext;

            // Load tasks from database
            var tasks = db.TaskItems.Where(t => t.UserId == Global.CurrentUserId).ToList();
            // Bind to DataGridView
            dataGridViewDelete.DataSource = tasks;

            // Hide unwanted columns safely


            if (dataGridViewDelete.Columns.Contains("UserId"))
                dataGridViewDelete.Columns["UserId"].Visible = false;

            if (dataGridViewDelete.Columns.Contains("CategoryId"))
                dataGridViewDelete.Columns["CategoryId"].Visible = false;

            if (dataGridViewDelete.Columns.Contains("User"))
                dataGridViewDelete.Columns["User"].Visible = false;

            if (dataGridViewDelete.Columns.Contains("Category"))
                dataGridViewDelete.Columns["Category"].Visible = false;

            // Format DueDate column (optional)
            if (dataGridViewDelete.Columns.Contains("DueDate"))
                dataGridViewDelete.Columns["DueDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // Reset styles first
            foreach (DataGridViewRow row in dataGridViewDelete.Rows)
            {
                if (row.IsNewRow) continue;

                row.DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = dataGridViewDelete.DefaultCellStyle.BackColor,
                    ForeColor = dataGridViewDelete.DefaultCellStyle.ForeColor
                };
            }



        }
        private void buttonDelete_Click(object sender, EventArgs e)
        {

            //var db = Global.DbContext;
            //int id = Convert.ToInt32(textBoxDeleteItem.Text);
            //var taskItem = db.TaskItems.Find(id);
            //if (taskItem != null)
            //{
            //    db.TaskItems.Remove(taskItem);
            //    db.SaveChanges();
            //    MessageBox.Show("Item deleted successfully.");
            //    DisplayTaskItem();
            //}
            //else
            //{
            //    MessageBox.Show("Item not found.");

            //}
            if (dataGridViewDelete.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a task to delete.");
                return;
            }
            var selectedRow = dataGridViewDelete.SelectedRows[0];
            int taskId = (int)selectedRow.Cells["Id"].Value;
            var db = Global.DbContext;
            var taskItem = db.TaskItems.Find(taskId);
            if (taskItem != null) {
                var confirmResult = MessageBox.Show("Are you sure to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    db.TaskItems.Remove(taskItem);
                    db.SaveChanges();
                    MessageBox.Show("Item deleted successfully.");
                    DisplayTaskItem();
                    textBoxDeleteItem.Clear();
                }
            }
            else
            {
                MessageBox.Show("Item not found.");
            }
            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new Home());

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new Home());
        }

        private void DeleteItemForm_Resize(object sender, EventArgs e)
        {
            dataGridViewDelete.Width = this.Width / 2;
        }

        private void dataGridViewDelete_SelectionChanged(object sender, EventArgs e)
        {
        
            if (dataGridViewDelete.SelectedRows.Count > 0)
            {
                var row = dataGridViewDelete.SelectedRows[0];

                textBoxDeleteItem.Text = row.Cells["Title"].Value.ToString();
            }
        
        }
    }
}
