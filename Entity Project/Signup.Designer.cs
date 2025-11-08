namespace Entity_Project
{
    partial class Signup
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
            tableLayoutPanel1 = new TableLayoutPanel();
            label4 = new Label();
            textBoxConfirmPassword = new TextBox();
            textBoxUserEmail = new TextBox();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            textBoxUserName = new TextBox();
            textBoxUserPassword = new TextBox();
            button1 = new Button();
            linkLabelLogin = new LinkLabel();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AccessibleDescription = " ";
            tableLayoutPanel1.Anchor = AnchorStyles.Top;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(textBoxConfirmPassword, 1, 3);
            tableLayoutPanel1.Controls.Add(textBoxUserEmail, 1, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(textBoxUserName, 1, 0);
            tableLayoutPanel1.Controls.Add(textBoxUserPassword, 1, 2);
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.Location = new Point(193, 24);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 83F));
            tableLayoutPanel1.Size = new Size(360, 314);
            tableLayoutPanel1.TabIndex = 9;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Location = new Point(3, 265);
            label4.Margin = new Padding(3);
            label4.Name = "label4";
            label4.Size = new Size(104, 15);
            label4.TabIndex = 10;
            label4.Text = "Confirm Password";
            // 
            // textBoxConfirmPassword
            // 
            textBoxConfirmPassword.Anchor = AnchorStyles.None;
            textBoxConfirmPassword.Location = new Point(142, 261);
            textBoxConfirmPassword.Name = "textBoxConfirmPassword";
            textBoxConfirmPassword.Size = new Size(186, 23);
            textBoxConfirmPassword.TabIndex = 11;
            // 
            // textBoxUserEmail
            // 
            textBoxUserEmail.Anchor = AnchorStyles.None;
            textBoxUserEmail.Location = new Point(141, 104);
            textBoxUserEmail.Name = "textBoxUserEmail";
            textBoxUserEmail.Size = new Size(188, 23);
            textBoxUserEmail.TabIndex = 9;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(35, 31);
            label1.Margin = new Padding(3);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(26, 185);
            label3.Margin = new Padding(3);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 8;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(37, 108);
            label2.Margin = new Padding(3);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 7;
            label2.Text = "Email";
            // 
            // textBoxUserName
            // 
            textBoxUserName.Anchor = AnchorStyles.None;
            textBoxUserName.Location = new Point(139, 27);
            textBoxUserName.Name = "textBoxUserName";
            textBoxUserName.Size = new Size(191, 23);
            textBoxUserName.TabIndex = 7;
            // 
            // textBoxUserPassword
            // 
            textBoxUserPassword.Anchor = AnchorStyles.None;
            textBoxUserPassword.Location = new Point(142, 181);
            textBoxUserPassword.Name = "textBoxUserPassword";
            textBoxUserPassword.Size = new Size(186, 23);
            textBoxUserPassword.TabIndex = 8;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top;
            button1.Location = new Point(312, 344);
            button1.Name = "button1";
            button1.Size = new Size(105, 37);
            button1.TabIndex = 10;
            button1.Text = "Signup";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // linkLabelLogin
            // 
            linkLabelLogin.Anchor = AnchorStyles.Bottom;
            linkLabelLogin.AutoSize = true;
            linkLabelLogin.Font = new Font("Segoe UI", 11F);
            linkLabelLogin.Location = new Point(347, 431);
            linkLabelLogin.Name = "linkLabelLogin";
            linkLabelLogin.Size = new Size(46, 20);
            linkLabelLogin.TabIndex = 11;
            linkLabelLogin.TabStop = true;
            linkLabelLogin.Text = "Login";
            linkLabelLogin.LinkClicked += linkLabelLogin_LinkClicked;
            // 
            // Signup
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(linkLabelLogin);
            Controls.Add(button1);
            Controls.Add(tableLayoutPanel1);
            Name = "Signup";
            Text = "Signup";
            Load += Signup_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox comboBoxStatusEdit;
        private TextBox textBoxCategoryIdEdit;
        private Label label6;
        private TextBox textBoxUserEmail;
        private Label label1;
        private Label label7;
        private Label label5;
        private Label label3;
        private Label label2;
        private TextBox textBoxUserName;
        private TextBox textBoxUserPassword;
        private Label label4;
        private TextBox textBoxConfirmPassword;
        private Button button1;
        private DateTimePicker dateTimePickerEdit;
        private ComboBox comboBoxPriorityEdit;
        private LinkLabel linkLabelLogin;
    }
}