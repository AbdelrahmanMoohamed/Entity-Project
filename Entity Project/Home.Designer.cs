namespace Entity_Project
{
    partial class Home
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            buttonCreateForm = new Button();
            buttonUpdateForm = new Button();
            buttonShowForm = new Button();
            buttonDeleteForm = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            comboBoxFilter = new ComboBox();
            buttonFilter = new Button();
            buttonShowAll = new Button();
            buttonSort = new Button();
            label2 = new Label();
            Logout = new Button();
            label3 = new Label();
            textBoxSearchTittle = new TextBox();
            buttonSearch = new Button();
            textBoxSeacrhDesc = new TextBox();
            label4 = new Label();
            button1 = new Button();
            lblTotalRows = new Label();
            lblCurrentPage = new Label();
            lblTotalPages = new Label();
            btnFirst = new Button();
            btnLast = new Button();
            btnNext = new Button();
            btnPrev = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // buttonCreateForm
            // 
            buttonCreateForm.Anchor = AnchorStyles.Top;
            buttonCreateForm.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            buttonCreateForm.Location = new Point(801, 341);
            buttonCreateForm.Name = "buttonCreateForm";
            buttonCreateForm.Size = new Size(124, 49);
            buttonCreateForm.TabIndex = 0;
            buttonCreateForm.Text = "Create Task";
            buttonCreateForm.UseVisualStyleBackColor = true;
            buttonCreateForm.Click += buttonCreateForm_Click;
            // 
            // buttonUpdateForm
            // 
            buttonUpdateForm.Anchor = AnchorStyles.Top;
            buttonUpdateForm.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            buttonUpdateForm.Location = new Point(801, 538);
            buttonUpdateForm.Name = "buttonUpdateForm";
            buttonUpdateForm.Size = new Size(124, 49);
            buttonUpdateForm.TabIndex = 1;
            buttonUpdateForm.Text = "Update Task";
            buttonUpdateForm.UseVisualStyleBackColor = true;
            buttonUpdateForm.Click += buttonUpdateForm_Click;
            // 
            // buttonShowForm
            // 
            buttonShowForm.Anchor = AnchorStyles.Top;
            buttonShowForm.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            buttonShowForm.Location = new Point(801, 402);
            buttonShowForm.Name = "buttonShowForm";
            buttonShowForm.Size = new Size(149, 45);
            buttonShowForm.TabIndex = 2;
            buttonShowForm.Text = "Show All Tasks";
            buttonShowForm.UseVisualStyleBackColor = true;
            buttonShowForm.Click += buttonShowForm_Click;
            // 
            // buttonDeleteForm
            // 
            buttonDeleteForm.Anchor = AnchorStyles.Top;
            buttonDeleteForm.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            buttonDeleteForm.Location = new Point(801, 473);
            buttonDeleteForm.Name = "buttonDeleteForm";
            buttonDeleteForm.Size = new Size(124, 45);
            buttonDeleteForm.TabIndex = 3;
            buttonDeleteForm.Text = "Delete Task";
            buttonDeleteForm.UseVisualStyleBackColor = true;
            buttonDeleteForm.Click += buttonDeleteForm_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.InactiveCaption;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Location = new Point(0, 39);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1085, 249);
            dataGridView1.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label1.Location = new Point(114, 395);
            label1.Name = "label1";
            label1.Size = new Size(131, 20);
            label1.TabIndex = 5;
            label1.Text = "Filter by Status";
            // 
            // comboBoxFilter
            // 
            comboBoxFilter.Anchor = AnchorStyles.Top;
            comboBoxFilter.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            comboBoxFilter.FormattingEnabled = true;
            comboBoxFilter.Location = new Point(244, 392);
            comboBoxFilter.Name = "comboBoxFilter";
            comboBoxFilter.Size = new Size(158, 28);
            comboBoxFilter.TabIndex = 6;
            // 
            // buttonFilter
            // 
            buttonFilter.Anchor = AnchorStyles.Top;
            buttonFilter.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            buttonFilter.Location = new Point(408, 395);
            buttonFilter.Name = "buttonFilter";
            buttonFilter.Size = new Size(75, 26);
            buttonFilter.TabIndex = 7;
            buttonFilter.Text = "Filter";
            buttonFilter.UseVisualStyleBackColor = true;
            buttonFilter.Click += buttonFilter_Click;
            // 
            // buttonShowAll
            // 
            buttonShowAll.Anchor = AnchorStyles.Top;
            buttonShowAll.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            buttonShowAll.Location = new Point(50, 295);
            buttonShowAll.Name = "buttonShowAll";
            buttonShowAll.Size = new Size(176, 34);
            buttonShowAll.TabIndex = 8;
            buttonShowAll.Text = "Show Tasks ";
            buttonShowAll.UseVisualStyleBackColor = true;
            buttonShowAll.Click += buttonShowAll_Click;
            // 
            // buttonSort
            // 
            buttonSort.Anchor = AnchorStyles.Top;
            buttonSort.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            buttonSort.Location = new Point(268, 356);
            buttonSort.Name = "buttonSort";
            buttonSort.Size = new Size(75, 29);
            buttonSort.TabIndex = 15;
            buttonSort.Text = "Sort";
            buttonSort.UseVisualStyleBackColor = true;
            buttonSort.Click += buttonSort_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(114, 360);
            label2.Name = "label2";
            label2.Size = new Size(148, 20);
            label2.TabIndex = 13;
            label2.Text = "Sort by Due Date";
            // 
            // Logout
            // 
            Logout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Logout.AutoSize = true;
            Logout.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            Logout.Location = new Point(1012, 607);
            Logout.Name = "Logout";
            Logout.Size = new Size(75, 31);
            Logout.TabIndex = 16;
            Logout.Text = "Logout";
            Logout.UseVisualStyleBackColor = true;
            Logout.Click += Logout_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(114, 442);
            label3.Name = "label3";
            label3.Size = new Size(134, 20);
            label3.TabIndex = 17;
            label3.Text = "Search by Tittle";
            // 
            // textBoxSearchTittle
            // 
            textBoxSearchTittle.Anchor = AnchorStyles.Top;
            textBoxSearchTittle.Location = new Point(254, 442);
            textBoxSearchTittle.Name = "textBoxSearchTittle";
            textBoxSearchTittle.Size = new Size(165, 23);
            textBoxSearchTittle.TabIndex = 18;
            // 
            // buttonSearch
            // 
            buttonSearch.Anchor = AnchorStyles.Top;
            buttonSearch.Location = new Point(437, 456);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(75, 23);
            buttonSearch.TabIndex = 19;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // textBoxSeacrhDesc
            // 
            textBoxSeacrhDesc.Anchor = AnchorStyles.Top;
            textBoxSeacrhDesc.Location = new Point(251, 477);
            textBoxSeacrhDesc.Name = "textBoxSeacrhDesc";
            textBoxSeacrhDesc.Size = new Size(165, 23);
            textBoxSeacrhDesc.TabIndex = 21;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label4.Location = new Point(63, 480);
            label4.Name = "label4";
            label4.Size = new Size(185, 20);
            label4.TabIndex = 20;
            label4.Text = "Search by Description";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top;
            button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button1.Location = new Point(251, 519);
            button1.Name = "button1";
            button1.Size = new Size(186, 32);
            button1.TabIndex = 22;
            button1.Text = "Group tasks By Priority";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblTotalRows
            // 
            lblTotalRows.AutoSize = true;
            lblTotalRows.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalRows.Location = new Point(97, 15);
            lblTotalRows.Name = "lblTotalRows";
            lblTotalRows.Size = new Size(19, 21);
            lblTotalRows.TabIndex = 23;
            lblTotalRows.Text = "0";
            // 
            // lblCurrentPage
            // 
            lblCurrentPage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCurrentPage.AutoSize = true;
            lblCurrentPage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCurrentPage.Location = new Point(931, 15);
            lblCurrentPage.Name = "lblCurrentPage";
            lblCurrentPage.Size = new Size(19, 21);
            lblCurrentPage.TabIndex = 25;
            lblCurrentPage.Text = "0";
            // 
            // lblTotalPages
            // 
            lblTotalPages.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalPages.AutoSize = true;
            lblTotalPages.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalPages.Location = new Point(990, 15);
            lblTotalPages.Name = "lblTotalPages";
            lblTotalPages.Size = new Size(19, 21);
            lblTotalPages.TabIndex = 28;
            lblTotalPages.Text = "0";
            // 
            // btnFirst
            // 
            btnFirst.Anchor = AnchorStyles.Top;
            btnFirst.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnFirst.Location = new Point(293, 294);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(83, 35);
            btnFirst.TabIndex = 30;
            btnFirst.Text = "First";
            btnFirst.UseVisualStyleBackColor = true;
            btnFirst.Click += btnFirst_Click;
            // 
            // btnLast
            // 
            btnLast.Anchor = AnchorStyles.Top;
            btnLast.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnLast.Location = new Point(560, 294);
            btnLast.Name = "btnLast";
            btnLast.Size = new Size(83, 35);
            btnLast.TabIndex = 31;
            btnLast.Text = "Last";
            btnLast.UseVisualStyleBackColor = true;
            btnLast.Click += btnLast_Click;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Top;
            btnNext.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnNext.Location = new Point(471, 294);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(83, 35);
            btnNext.TabIndex = 32;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrev
            // 
            btnPrev.Anchor = AnchorStyles.Top;
            btnPrev.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnPrev.Location = new Point(382, 294);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(83, 35);
            btnPrev.TabIndex = 33;
            btnPrev.Text = "Prev";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnPrev);
            Controls.Add(btnNext);
            Controls.Add(btnLast);
            Controls.Add(btnFirst);
            Controls.Add(lblTotalPages);
            Controls.Add(lblCurrentPage);
            Controls.Add(lblTotalRows);
            Controls.Add(button1);
            Controls.Add(textBoxSeacrhDesc);
            Controls.Add(label4);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearchTittle);
            Controls.Add(label3);
            Controls.Add(Logout);
            Controls.Add(buttonSort);
            Controls.Add(label2);
            Controls.Add(buttonShowAll);
            Controls.Add(buttonFilter);
            Controls.Add(comboBoxFilter);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(buttonDeleteForm);
            Controls.Add(buttonShowForm);
            Controls.Add(buttonUpdateForm);
            Controls.Add(buttonCreateForm);
            Name = "Home";
            Size = new Size(1088, 639);
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCreateForm;
        private Button buttonUpdateForm;
        private Button buttonShowForm;
        private Button buttonDeleteForm;
        private DataGridView dataGridView1;
        private Label label1;
        private ComboBox comboBoxFilter;
        private Button buttonFilter;
        private Button buttonShowAll;
        private Button buttonSort;
        private Label label2;
        private Button Logout;
        private Label label3;
        private TextBox textBoxSearchTittle;
        private Button buttonSearch;
        private TextBox textBoxSeacrhDesc;
        private Label label4;
        private Button button1;
        private Label lblTotalRows;
        private Label lblCurrentPage;
        private Label lblTotalPages;
        private Button btnFirst;
        private Button btnLast;
        private Button btnNext;
        private Button btnPrev;
    }
}
