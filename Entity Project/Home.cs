namespace Entity_Project
{
    public partial class Home : UserControl
    {
        private int currentPage = 1;
        private int pageSize = 5; // number of rows per page
        private int totalRows = 0;
        private int totalPages = 0;
        public Home()
        {
            InitializeComponent();
            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            DisplayTaskItem(1);
        }

        private List<dynamic> GetGridData()
        {
            return (dataGridView1.DataSource as IEnumerable<dynamic>)?.ToList() ?? new List<dynamic>();
        }
        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "DueDate" && e.Value != null)
            {
                if (DateTime.TryParse(e.Value.ToString(), out DateTime dueDate))
                {
                    if (dueDate.Date < DateTime.Now.Date) // overdue
                    {
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.IndianRed;
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        // reset to default if not overdue
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }
        void DisplayTaskItem(int page = 1)
        {
            currentPage = page;

            var db = Global.DbContext;

            // Count total rows
            totalRows = db.TaskItems.Count(t => t.UserId == Global.CurrentUserId);
            totalPages = (int)Math.Ceiling((double)totalRows / pageSize);

            // Fetch only current page with CategoryName
            var tasks = db.TaskItems
                          .Where(t => t.UserId == Global.CurrentUserId)
                          .OrderBy(t => t.Id)
                          .Skip((page - 1) * pageSize)
                          .Take(pageSize)
                          .Select(t => new
                          {
                              //t.Id,
                              t.Title,
                              t.Description,
                              t.DueDate,
                              t.Priority,
                              t.Status,
                              CategoryName = t.Category.Name  // ✅ show category name
                          })
                          .ToList();

            dataGridView1.DataSource = tasks;

            // Hide unwanted columns (Id optional)
            if (dataGridView1.Columns.Contains("Id"))
                dataGridView1.Columns["Id"].Visible = false;

            // Format DueDate
            if (dataGridView1.Columns.Contains("DueDate"))
                dataGridView1.Columns["DueDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // Reset row styles
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                row.DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = dataGridView1.DefaultCellStyle.BackColor,
                    ForeColor = dataGridView1.DefaultCellStyle.ForeColor
                };
            }

            // Update page info
            lblTotalRows.Text = $"Total Rows: {totalRows}";
            lblCurrentPage.Text = $"Page: {currentPage}";
            lblTotalPages.Text = $"of {totalPages}";
        }




        private void Form1_Load_1(object sender, EventArgs e)
        {
            BackColor = Color.AntiqueWhite;
            DisplayTaskItem(1);
            comboBoxFilter.DataSource = new BindingSource(new Dictionary<int, string>
            {
                 { 0, "-- Select Status --" },
                 { 1, "Pending" },
                 { 2, "In Progress" },
                 { 3, "Completed" }
            }, null);
            comboBoxFilter.DisplayMember = "Value";
            comboBoxFilter.ValueMember = "Key";



        }

        private void buttonCreateForm_Click(object sender, EventArgs e)
        {

            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new CreateItemForm());
        }

        private void buttonUpdateForm_Click(object sender, EventArgs e)
        {
            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new UpdateItemForm());

        }

        private void buttonShowForm_Click(object sender, EventArgs e)
        {

            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new ShowItemForm());
        }

        private void buttonDeleteForm_Click(object sender, EventArgs e)
        {
            Entity_Project.Container container = (Entity_Project.Container)this.FindForm();
            container.LoadUserControl(new DeleteItemForm());
        }

        //private void buttonFilter_Click(object sender, EventArgs e)
        //{

        //    if (comboBoxFilter.SelectedItem == null)
        //    {
        //        MessageBox.Show("Please select a status to filter.");
        //        return;
        //    }

        //    int selectedStatus = ((KeyValuePair<int, string>)comboBoxFilter.SelectedItem).Key;
        //    if (selectedStatus == 0)
        //    {
        //        MessageBox.Show("Please select a valid status.");
        //        return;
        //    }

        //    var gridData = GetGridData();
        //    if (gridData.Count == 0) return;

        //    var filtered = gridData
        //        .Where(t => (int)t.Status == selectedStatus)
        //        .ToList();

        //    dataGridView1.DataSource = filtered;
        //}
        private void buttonFilter_Click(object sender, EventArgs e)
        {
            if (comboBoxFilter.SelectedItem == null)
            {
                MessageBox.Show("Please select a status to filter.");
                return;
            }

            int selectedStatus = ((KeyValuePair<int, string>)comboBoxFilter.SelectedItem).Key;
            if (selectedStatus == 0)
            {
                MessageBox.Show("Please select a valid status.");
                return;
            }

            var db = Global.DbContext;

            // Count total rows after filter
            totalRows = db.TaskItems.Count(t =>
                t.UserId == Global.CurrentUserId && (int)t.Status == selectedStatus);

            totalPages = (int)Math.Ceiling((double)totalRows / pageSize);
            currentPage = 1; // reset to first page when applying filter

            // Fetch only current page of filtered data
            var filtered = db.TaskItems
                .Where(t => t.UserId == Global.CurrentUserId && (int)t.Status == selectedStatus)
                .OrderBy(t => t.Id)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.Priority,
                    t.Status,
                    CategoryName = t.Category.Name
                })
                .ToList();

            dataGridView1.DataSource = filtered;

            if (dataGridView1.Columns.Contains("DueDate"))
                dataGridView1.Columns["DueDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

            // Update page info
            lblTotalRows.Text = $"Total Rows: {totalRows}";
            lblCurrentPage.Text = $"Page: {currentPage}";
            lblTotalPages.Text = $"of {totalPages}";
        }



        private void buttonShowAll_Click(object sender, EventArgs e)
        {
            DisplayTaskItem(currentPage);
        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            var gridData = GetGridData();
            if (gridData.Count == 0) return;

            var sorted = gridData.OrderBy(t => t.DueDate).ToList();
            dataGridView1.DataSource = sorted;
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            Application.Restart();

        }

        //private void buttonSearch_Click(object sender, EventArgs e)
        //{


        //    string titleSearch = textBoxSearchTittle.Text.Trim().ToLower();
        //    string descSearch = textBoxSeacrhDesc.Text.Trim().ToLower();

        //    var gridData = GetGridData();
        //    if (gridData.Count == 0) return;

        //    var searched = gridData.Where(t =>
        //        (string.IsNullOrEmpty(titleSearch) || t.Title.ToLower().Contains(titleSearch)) &&
        //        (string.IsNullOrEmpty(descSearch) || t.Description.ToLower().Contains(descSearch))
        //    ).ToList();

        //    dataGridView1.DataSource = searched;
        //}

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string titleSearch = textBoxSearchTittle.Text.Trim().ToLower();
            string descSearch = textBoxSeacrhDesc.Text.Trim().ToLower();

            var db = Global.DbContext;

            var searched = db.TaskItems
                .Where(t => t.UserId == Global.CurrentUserId &&
                    (string.IsNullOrEmpty(titleSearch) || t.Title.ToLower().Contains(titleSearch)) &&
                    (string.IsNullOrEmpty(descSearch) || t.Description.ToLower().Contains(descSearch)))
                .Select(t => new
                {
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.Priority,
                    t.Status,
                    CategoryName = t.Category.Name
                })
                .ToList();

            dataGridView1.DataSource = searched;

            if (dataGridView1.Columns.Contains("DueDate"))
                dataGridView1.Columns["DueDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void button1_Click(object sender, EventArgs e)//Group by priority
        {
            var db = Global.DbContext;
            var tasks = db.TaskItems.Where(t => t.UserId == Global.CurrentUserId).GroupBy(t => t.Priority).ToList();
            dataGridView1.DataSource = tasks.Select(g => new
            {
                Priority = g.Key,
                Count = g.Count(),
                Tasks = string.Join(", ", g.Select(t => t.Title)),
                OverdueCount = g.Count(t => t.DueDate < DateTime.Now),



            }).ToList();

        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            DisplayTaskItem(1);
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
                DisplayTaskItem(currentPage - 1);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
                DisplayTaskItem(currentPage + 1);
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            DisplayTaskItem(totalPages);
        }

    }
}
