namespace Entity_Project
{
    partial class CreateItemForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewCreate = new DataGridView();
            tableLayoutPanel1 = new TableLayoutPanel();
            comboBoxStatus = new ComboBox();
            label1 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            dateTimePicker = new DateTimePicker();
            label7 = new Label();
            textBoxCategoryName = new TextBox();
            comboBoxPriority = new ComboBox();
            textBoxTittle = new TextBox();
            textBoxDescription = new TextBox();
            label2 = new Label();
            buttonCreate = new Button();
            buttonBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCreate).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewCreate
            // 
            dataGridViewCreate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCreate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCreate.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewCreate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCreate.Location = new Point(0, 0);
            dataGridViewCreate.Name = "dataGridViewCreate";
            dataGridViewCreate.Size = new Size(356, 455);
            dataGridViewCreate.TabIndex = 5;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AccessibleDescription = " ";
            tableLayoutPanel1.Anchor = AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(comboBoxStatus, 1, 4);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label5, 0, 4);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(dateTimePicker, 1, 2);
            tableLayoutPanel1.Controls.Add(label7, 0, 5);
            tableLayoutPanel1.Controls.Add(textBoxCategoryName, 1, 5);
            tableLayoutPanel1.Controls.Add(comboBoxPriority, 1, 3);
            tableLayoutPanel1.Controls.Add(textBoxTittle, 1, 0);
            tableLayoutPanel1.Controls.Add(textBoxDescription, 1, 1);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.Location = new Point(474, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.Size = new Size(323, 369);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.Anchor = AnchorStyles.None;
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Location = new Point(128, 263);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(162, 23);
            comboBoxStatus.TabIndex = 15;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(31, 23);
            label1.Margin = new Padding(3);
            label1.Name = "label1";
            label1.Size = new Size(33, 15);
            label1.TabIndex = 0;
            label1.Text = "Tittle";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Location = new Point(28, 267);
            label5.Margin = new Padding(3);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 10;
            label5.Text = "Status";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Location = new Point(25, 206);
            label4.Margin = new Padding(3);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 9;
            label4.Text = "Priority";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(22, 145);
            label3.Margin = new Padding(3);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 8;
            label3.Text = "DueDate";
            // 
            // dateTimePicker
            // 
            dateTimePicker.Anchor = AnchorStyles.None;
            dateTimePicker.Format = DateTimePickerFormat.Short;
            dateTimePicker.Location = new Point(132, 141);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(155, 23);
            dateTimePicker.TabIndex = 13;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.AutoSize = true;
            label7.Location = new Point(3, 329);
            label7.Margin = new Padding(3);
            label7.Name = "label7";
            label7.Size = new Size(90, 15);
            label7.TabIndex = 12;
            label7.Text = "Category Name";
            // 
            // textBoxCategoryName
            // 
            textBoxCategoryName.Anchor = AnchorStyles.None;
            textBoxCategoryName.Location = new Point(132, 325);
            textBoxCategoryName.Name = "textBoxCategoryName";
            textBoxCategoryName.Size = new Size(154, 23);
            textBoxCategoryName.TabIndex = 10;
            // 
            // comboBoxPriority
            // 
            comboBoxPriority.Anchor = AnchorStyles.None;
            comboBoxPriority.FormattingEnabled = true;
            comboBoxPriority.Location = new Point(128, 202);
            comboBoxPriority.Name = "comboBoxPriority";
            comboBoxPriority.Size = new Size(162, 23);
            comboBoxPriority.TabIndex = 14;
            // 
            // textBoxTittle
            // 
            textBoxTittle.Anchor = AnchorStyles.None;
            textBoxTittle.Location = new Point(134, 19);
            textBoxTittle.Name = "textBoxTittle";
            textBoxTittle.Size = new Size(151, 23);
            textBoxTittle.TabIndex = 7;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Anchor = AnchorStyles.None;
            textBoxDescription.Location = new Point(134, 80);
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(150, 23);
            textBoxDescription.TabIndex = 9;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(14, 84);
            label2.Margin = new Padding(3);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 7;
            label2.Text = "Description";
            // 
            // buttonCreate
            // 
            buttonCreate.AccessibleDescription = " ";
            buttonCreate.Anchor = AnchorStyles.Right;
            buttonCreate.Location = new Point(474, 388);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(142, 52);
            buttonCreate.TabIndex = 7;
            buttonCreate.Text = "Create";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // buttonBack
            // 
            buttonBack.AccessibleDescription = " ";
            buttonBack.Anchor = AnchorStyles.Right;
            buttonBack.Location = new Point(632, 388);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(165, 52);
            buttonBack.TabIndex = 8;
            buttonBack.Text = "Back Home";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click;
            // 
            // CreateItemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(buttonBack);
            Controls.Add(buttonCreate);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(dataGridViewCreate);
            Name = "CreateItemForm";
            Size = new Size(800, 453);
            Load += CreateItemForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCreate).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewCreate;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox textBoxDescription;
        private TextBox textBoxTittle;
        private DateTimePicker dateTimePicker;
        private ComboBox comboBoxPriority;
        private ComboBox comboBoxStatus;
        private Button buttonCreate;
        private Button buttonBack;
        private Label label7;
        private TextBox textBoxCategoryName;
    }
}