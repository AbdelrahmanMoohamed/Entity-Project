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
    public partial class CreateItemForm : UserControl
    {
        public CreateItemForm()
        {
            InitializeComponent();
            dataGridViewCreate.CellFormatting += DataGridView1_CellFormatting;
            DisplayTaskItem();
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewCreate.Columns[e.ColumnIndex].Name == "DueDate" && e.Value != null)
            {
                if (DateTime.TryParse(e.Value.ToString(), out DateTime dueDate))
                {
                    if (dueDate.Date < DateTime.Now.Date) // overdue
                    {
                        dataGridViewCreate.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.IndianRed;
                        dataGridViewCreate.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        // reset to default if not overdue
                        dataGridViewCreate.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                        dataGridViewCreate.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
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
            dataGridViewCreate.DataSource = tasks;

            // Hide unwanted columns safely
            //if (dataGridViewCreate.Columns.Contains("Id"))
            //    dataGridViewCreate.Columns["Id"].Visible = false;

            if (dataGridViewCreate.Columns.Contains("UserId"))
                dataGridViewCreate.Columns["UserId"].Visible = false;

            if (dataGridViewCreate.Columns.Contains("CategoryId"))
                dataGridViewCreate.Columns["CategoryId"].Visible = false;

            if (dataGridViewCreate.Columns.Contains("User"))
                dataGridViewCreate.Columns["User"].Visible = false;

            if (dataGridViewCreate.Columns.Contains("Category"))
                dataGridViewCreate.Columns["Category"].Visible = false;

            // Format DueDate column (optional)
            if (dataGridViewCreate.Columns.Contains("DueDate"))
                dataGridViewCreate.Columns["DueDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // Reset styles first
            foreach (DataGridViewRow row in dataGridViewCreate.Rows)
            {
                if (row.IsNewRow) continue;

                row.DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = dataGridViewCreate.DefaultCellStyle.BackColor,
                    ForeColor = dataGridViewCreate.DefaultCellStyle.ForeColor
                };
            }



        }

        private void CreateItemForm_Load(object sender, EventArgs e)
        {
            BackColor = Color.AntiqueWhite;
            comboBoxPriority.Items.AddRange(new string[] { "Low", "Medium", "High" });
            comboBoxStatus.Items.AddRange(new Dictionary<int, string> {
                {1, "Pending" },
                {2, "In Progress" },
                {3, "Completed" }
            }.Values.ToArray());

            comboBoxStatus.SelectedIndex = 0;
            comboBoxPriority.SelectedIndex = 0;

            DisplayTaskItem();


        }

        internal void buttonCreate_Click(object sender, EventArgs e)
        {
            var db = Global.DbContext;
            textBoxTittle.Text = textBoxTittle.Text.Trim();
            if (string.IsNullOrWhiteSpace(textBoxTittle.Text))
            {
                MessageBox.Show("Title is required.");
                return;
            }
            textBoxDescription.Text = textBoxDescription.Text.Trim();
            if (string.IsNullOrWhiteSpace(textBoxDescription.Text))
            {
                MessageBox.Show("Description is required.");
                return;
            }

            comboBoxPriority.Text = comboBoxPriority.Text.Trim();
            if (string.IsNullOrWhiteSpace(comboBoxPriority.Text))
            {
                MessageBox.Show("Priority is required.");
                return;
            }
            comboBoxStatus.Text = comboBoxStatus.Text.Trim();
            if (string.IsNullOrWhiteSpace(comboBoxStatus.Text))
            {
                MessageBox.Show("Status is required.");
                return;
            }

            int? UserId = Global.CurrentUserId;
            
            if(string.IsNullOrWhiteSpace(textBoxCategoryName.Text))
            {
                MessageBox.Show("Category is required.");
                return;
            }
            textBoxCategoryName.Text = textBoxCategoryName.Text.Trim();
            var category = db.Category.FirstOrDefault(c => c.Name == textBoxCategoryName.Text );

            var newTaskItem = new TaskItem
            {
                Title = textBoxTittle.Text,
                Description = textBoxDescription.Text,
                DueDate = dateTimePicker.Value.Date,
                Priority = comboBoxPriority.Text,
                Status = (StatusEnum)(comboBoxStatus.SelectedIndex + 1),
                UserId = UserId ?? 0,
                CategoryId = category != null ? category.Id : 0 // Default to 0 if category not found
            };
            db.TaskItems.Add(newTaskItem);
            db.SaveChanges();
            MessageBox.Show("Task Item Created Successfully!");
            DisplayTaskItem();

            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new Home());
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new Home());
        }
    }
}
