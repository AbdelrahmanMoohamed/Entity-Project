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
    public partial class UpdateItemForm : UserControl
    {
        public UpdateItemForm()
        {
            InitializeComponent();
            dataGridViewEdit.CellFormatting += DataGridView1_CellFormatting;
            DisplayTaskItem();
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewEdit.Columns[e.ColumnIndex].Name == "DueDate" && e.Value != null)
            {
                if (DateTime.TryParse(e.Value.ToString(), out DateTime dueDate))
                {
                    if (dueDate.Date < DateTime.Now.Date) // overdue
                    {
                        dataGridViewEdit.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.IndianRed;
                        dataGridViewEdit.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        // reset to default if not overdue
                        dataGridViewEdit.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                        dataGridViewEdit.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }
        void DisplayTaskItem()
        {
            var db = Global.DbContext;

            var tasks = db.TaskItems
                          .Where(t => t.UserId == Global.CurrentUserId)
                          .Select(t => new
                          {
                              t.Id, // 👈 keep Id internally (for updates) but hide it
                              t.Title,
                              t.Description,
                              t.DueDate,
                              t.Priority,
                              t.Status,
                              CategoryName = t.Category.Name
                          })
                          .ToList();

            dataGridViewEdit.DataSource = tasks;

            if (dataGridViewEdit.Columns.Contains("Id"))
                dataGridViewEdit.Columns["Id"].Visible = false;

            if (dataGridViewEdit.Columns.Contains("DueDate"))
                dataGridViewEdit.Columns["DueDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }




        private void UpdateItemForm_Load(object sender, EventArgs e)
        {
            // Populate Priority ComboBox (string)
            comboBoxPriorityEdit.Items.Clear();
            comboBoxPriorityEdit.Items.AddRange(new string[] { "Low", "Medium", "High" });

            // Populate Status ComboBox (enum)
            comboBoxStatusEdit.DataSource = Enum.GetValues(typeof(StatusEnum));
            BackColor = Color.AntiqueWhite;
            DisplayTaskItem();




        }



        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            var db = Global.DbContext;

            if (dataGridViewEdit.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a task to update.");
                return;
            }

            var selectedRow = dataGridViewEdit.SelectedRows[0];
            int taskId = (int)selectedRow.Cells["Id"].Value;

            var taskItem = db.TaskItems.Find(taskId);
            if (taskItem == null)
            {
                MessageBox.Show("Task not found.");
                return;
            }

            taskItem.Title = textBoxTittleEdit.Text;
            taskItem.Description = textBoxDescriptionEdit.Text;
            taskItem.Priority = comboBoxPriorityEdit.SelectedItem?.ToString();
            taskItem.Status = (StatusEnum)comboBoxStatusEdit.SelectedItem;
            taskItem.DueDate = dateTimePickerEdit.Value;
            taskItem.UserId = Global.CurrentUserId;

            // ✅ Find category by name instead of using Id
            string categoryName = textBoxCategoryIdEdit.Text.Trim();
            var category = db.Category.FirstOrDefault(c => c.Name == categoryName);

            if (category != null)
            {
                taskItem.Category = category; // 👈 assign entity directly
            }
            else
            {
                MessageBox.Show("Invalid category name.");
                return;
            }

            db.SaveChanges();
            MessageBox.Show("Task Item Updated Successfully!");
            DisplayTaskItem();
        }


        private void buttonBack_Click(object sender, EventArgs e)
        {
            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new Home());
        }

        private void dataGridViewEdit_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewEdit.SelectedRows.Count > 0)
            {
                var row = dataGridViewEdit.SelectedRows[0];

                textBoxTittleEdit.Text = row.Cells["Title"].Value?.ToString();
                textBoxDescriptionEdit.Text = row.Cells["Description"].Value?.ToString();
                comboBoxPriorityEdit.SelectedItem = row.Cells["Priority"].Value?.ToString();

                if (row.Cells["Status"].Value != null)
                    comboBoxStatusEdit.SelectedItem = Enum.Parse(typeof(StatusEnum), row.Cells["Status"].Value.ToString());

                if (row.Cells["DueDate"].Value != null)
                    dateTimePickerEdit.Value = Convert.ToDateTime(row.Cells["DueDate"].Value);

                // ✅ Show CategoryName directly
                textBoxCategoryIdEdit.Text = row.Cells["CategoryName"].Value?.ToString();
            }
        }


    }
}