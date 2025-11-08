namespace Entity_Project
{
    partial class ShowItemForm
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
            dataGridViewShow = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewShow).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewShow
            // 
            dataGridViewShow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewShow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewShow.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewShow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewShow.Location = new Point(0, 0);
            dataGridViewShow.Name = "dataGridViewShow";
            dataGridViewShow.Size = new Size(335, 447);
            dataGridViewShow.TabIndex = 6;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Right;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Location = new Point(666, 402);
            button1.Name = "button1";
            button1.Size = new Size(131, 45);
            button1.TabIndex = 14;
            button1.Text = "Back Home";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ShowItemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(dataGridViewShow);
            Name = "ShowItemForm";
            Size = new Size(800, 450);
            Load += ShowItemForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewShow).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridViewShow;
        private Button button1;
    }
}