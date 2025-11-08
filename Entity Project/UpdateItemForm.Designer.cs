namespace Entity_Project
{
    partial class UpdateItemForm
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
            buttonUpdate = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            comboBoxStatusEdit = new ComboBox();
            textBoxDescriptionEdit = new TextBox();
            label1 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            textBoxTittleEdit = new TextBox();
            dateTimePickerEdit = new DateTimePicker();
            comboBoxPriorityEdit = new ComboBox();
            label7 = new Label();
            textBoxCategoryIdEdit = new TextBox();
            dataGridViewEdit = new DataGridView();
            buttonBack = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEdit).BeginInit();
            SuspendLayout();
            // 
            // buttonUpdate
            // 
            buttonUpdate.AccessibleDescription = " ";
            buttonUpdate.Anchor = AnchorStyles.Right;
            buttonUpdate.Location = new Point(449, 395);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(110, 40);
            buttonUpdate.TabIndex = 9;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AccessibleDescription = " ";
            tableLayoutPanel1.Anchor = AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(comboBoxStatusEdit, 1, 4);
            tableLayoutPanel1.Controls.Add(textBoxDescriptionEdit, 1, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label5, 0, 4);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(textBoxTittleEdit, 1, 0);
            tableLayoutPanel1.Controls.Add(dateTimePickerEdit, 1, 2);
            tableLayoutPanel1.Controls.Add(comboBoxPriorityEdit, 1, 3);
            tableLayoutPanel1.Controls.Add(label7, 0, 5);
            tableLayoutPanel1.Controls.Add(textBoxCategoryIdEdit, 1, 5);
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.Location = new Point(420, 55);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.Size = new Size(246, 334);
            tableLayoutPanel1.TabIndex = 8;
            // 
            // comboBoxStatusEdit
            // 
            comboBoxStatusEdit.Anchor = AnchorStyles.None;
            comboBoxStatusEdit.FormattingEnabled = true;
            comboBoxStatusEdit.Location = new Point(78, 236);
            comboBoxStatusEdit.Name = "comboBoxStatusEdit";
            comboBoxStatusEdit.Size = new Size(162, 23);
            comboBoxStatusEdit.TabIndex = 15;
            // 
            // textBoxDescriptionEdit
            // 
            textBoxDescriptionEdit.Anchor = AnchorStyles.None;
            textBoxDescriptionEdit.Location = new Point(84, 71);
            textBoxDescriptionEdit.Name = "textBoxDescriptionEdit";
            textBoxDescriptionEdit.Size = new Size(150, 23);
            textBoxDescriptionEdit.TabIndex = 9;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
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
            label5.Location = new Point(17, 240);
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
            label4.Location = new Point(14, 185);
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
            label3.Location = new Point(10, 130);
            label3.Margin = new Padding(3);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 8;
            label3.Text = "DueDate";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(3, 75);
            label2.Margin = new Padding(3);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 7;
            label2.Text = "Description";
            // 
            // textBoxTittleEdit
            // 
            textBoxTittleEdit.Anchor = AnchorStyles.None;
            textBoxTittleEdit.Location = new Point(84, 16);
            textBoxTittleEdit.Name = "textBoxTittleEdit";
            textBoxTittleEdit.Size = new Size(151, 23);
            textBoxTittleEdit.TabIndex = 7;
            // 
            // dateTimePickerEdit
            // 
            dateTimePickerEdit.Anchor = AnchorStyles.None;
            dateTimePickerEdit.Format = DateTimePickerFormat.Short;
            dateTimePickerEdit.Location = new Point(82, 126);
            dateTimePickerEdit.Name = "dateTimePickerEdit";
            dateTimePickerEdit.Size = new Size(155, 23);
            dateTimePickerEdit.TabIndex = 13;
            // 
            // comboBoxPriorityEdit
            // 
            comboBoxPriorityEdit.Anchor = AnchorStyles.None;
            comboBoxPriorityEdit.FormattingEnabled = true;
            comboBoxPriorityEdit.Location = new Point(78, 181);
            comboBoxPriorityEdit.Name = "comboBoxPriorityEdit";
            comboBoxPriorityEdit.Size = new Size(162, 23);
            comboBoxPriorityEdit.TabIndex = 14;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.AutoSize = true;
            label7.Location = new Point(4, 297);
            label7.Margin = new Padding(3);
            label7.Name = "label7";
            label7.Size = new Size(65, 15);
            label7.TabIndex = 12;
            label7.Text = "CategoryId";
            // 
            // textBoxCategoryIdEdit
            // 
            textBoxCategoryIdEdit.Anchor = AnchorStyles.None;
            textBoxCategoryIdEdit.Location = new Point(82, 293);
            textBoxCategoryIdEdit.Name = "textBoxCategoryIdEdit";
            textBoxCategoryIdEdit.Size = new Size(154, 23);
            textBoxCategoryIdEdit.TabIndex = 10;
            // 
            // dataGridViewEdit
            // 
            dataGridViewEdit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewEdit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEdit.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewEdit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEdit.Location = new Point(0, 0);
            dataGridViewEdit.Name = "dataGridViewEdit";
            dataGridViewEdit.Size = new Size(356, 455);
            dataGridViewEdit.TabIndex = 5;
            dataGridViewEdit.SelectionChanged += dataGridViewEdit_SelectionChanged;
            // 
            // buttonBack
            // 
            buttonBack.AccessibleDescription = " ";
            buttonBack.Anchor = AnchorStyles.Right;
            buttonBack.Location = new Point(578, 395);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(110, 40);
            buttonBack.TabIndex = 34;
            buttonBack.Text = "Back Home";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click;
            // 
            // UpdateItemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttonBack);
            Controls.Add(dataGridViewEdit);
            Controls.Add(buttonUpdate);
            Controls.Add(tableLayoutPanel1);
            Name = "UpdateItemForm";
            Size = new Size(800, 450);
            Load += UpdateItemForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEdit).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonUpdate;
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox comboBoxStatusEdit;
        private TextBox textBoxCategoryIdEdit;
        private TextBox textBoxDescriptionEdit;
        private Label label1;
        private Label label7;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox textBoxTittleEdit;
        private DateTimePicker dateTimePickerEdit;
        private ComboBox comboBoxPriorityEdit;
        private DataGridView dataGridViewEdit;
        private Button buttonBack;
    }
}