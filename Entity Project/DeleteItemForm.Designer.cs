namespace Entity_Project
{
    partial class DeleteItemForm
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
            dataGridViewDelete = new DataGridView();
            label1 = new Label();
            textBoxDeleteItem = new TextBox();
            buttonDelete = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDelete).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewDelete
            // 
            dataGridViewDelete.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewDelete.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDelete.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewDelete.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDelete.Location = new Point(0, 0);
            dataGridViewDelete.Name = "dataGridViewDelete";
            dataGridViewDelete.Size = new Size(335, 447);
            dataGridViewDelete.TabIndex = 6;
            dataGridViewDelete.SelectionChanged += dataGridViewDelete_SelectionChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(496, 205);
            label1.Name = "label1";
            label1.Size = new Size(87, 21);
            label1.TabIndex = 7;
            label1.Text = "Task Tittle";
            // 
            // textBoxDeleteItem
            // 
            textBoxDeleteItem.Anchor = AnchorStyles.Right;
            textBoxDeleteItem.Location = new Point(566, 207);
            textBoxDeleteItem.Name = "textBoxDeleteItem";
            textBoxDeleteItem.Size = new Size(180, 23);
            textBoxDeleteItem.TabIndex = 8;
            // 
            // buttonDelete
            // 
            buttonDelete.Anchor = AnchorStyles.Right;
            buttonDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonDelete.Location = new Point(496, 248);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(125, 49);
            buttonDelete.TabIndex = 9;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Right;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Location = new Point(627, 248);
            button1.Name = "button1";
            button1.Size = new Size(140, 49);
            button1.TabIndex = 15;
            button1.Text = "Back Home";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // DeleteItemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(buttonDelete);
            Controls.Add(textBoxDeleteItem);
            Controls.Add(label1);
            Controls.Add(dataGridViewDelete);
            Name = "DeleteItemForm";
            Size = new Size(800, 450);
            Load += DeleteItemForm_Load;
            Resize += DeleteItemForm_Resize;
            ((System.ComponentModel.ISupportInitialize)dataGridViewDelete).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewDelete;
        private Label label1;
        private TextBox textBoxDeleteItem;
        private Button buttonDelete;
        private Button button1;
    }
}