namespace FinalCSharpProject.WinFormsApp.Forms
{
    partial class RegisterUserForm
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
            firstNameTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            mobileNumberTextBox = new TextBox();
            nationalCodeTextBox = new TextBox();
            userSearchBtn = new Button();
            userCreationBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            userDataGridView = new DataGridView();
            mockDataBtn = new Button();
            label5 = new Label();
            birthDateTimePicker = new DateTimePicker();
            editBtn = new Button();
            logicalDelBtn = new Button();
            physicalDelBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)userDataGridView).BeginInit();
            SuspendLayout();
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(132, 23);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(250, 27);
            firstNameTextBox.TabIndex = 0;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(132, 67);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(250, 27);
            lastNameTextBox.TabIndex = 1;
            // 
            // mobileNumberTextBox
            // 
            mobileNumberTextBox.Location = new Point(132, 111);
            mobileNumberTextBox.Name = "mobileNumberTextBox";
            mobileNumberTextBox.Size = new Size(250, 27);
            mobileNumberTextBox.TabIndex = 2;
            // 
            // nationalCodeTextBox
            // 
            nationalCodeTextBox.Location = new Point(132, 156);
            nationalCodeTextBox.Name = "nationalCodeTextBox";
            nationalCodeTextBox.Size = new Size(250, 27);
            nationalCodeTextBox.TabIndex = 3;
            // 
            // userSearchBtn
            // 
            userSearchBtn.Location = new Point(288, 253);
            userSearchBtn.Name = "userSearchBtn";
            userSearchBtn.Size = new Size(94, 29);
            userSearchBtn.TabIndex = 4;
            userSearchBtn.Text = "جستجو";
            userSearchBtn.UseVisualStyleBackColor = true;
            // 
            // userCreationBtn
            // 
            userCreationBtn.Location = new Point(132, 253);
            userCreationBtn.Name = "userCreationBtn";
            userCreationBtn.Size = new Size(94, 29);
            userCreationBtn.TabIndex = 5;
            userCreationBtn.Text = "ایجاد";
            userCreationBtn.UseVisualStyleBackColor = true;
            userCreationBtn.Click += userCreationBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 26);
            label1.Name = "label1";
            label1.Size = new Size(27, 20);
            label1.TabIndex = 6;
            label1.Text = "نام";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 70);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 7;
            label2.Text = "نام خانوادگی";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 114);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 8;
            label3.Text = "شماره موبایل";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 159);
            label4.Name = "label4";
            label4.Size = new Size(56, 20);
            label4.TabIndex = 9;
            label4.Text = "کد ملی";
            // 
            // userDataGridView
            // 
            userDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            userDataGridView.Location = new Point(428, 12);
            userDataGridView.Name = "userDataGridView";
            userDataGridView.RowHeadersWidth = 51;
            userDataGridView.Size = new Size(932, 386);
            userDataGridView.TabIndex = 10;
            userDataGridView.CellClick += userDataGridView_CellClick;
            // 
            // mockDataBtn
            // 
            mockDataBtn.Location = new Point(132, 302);
            mockDataBtn.Name = "mockDataBtn";
            mockDataBtn.Size = new Size(250, 29);
            mockDataBtn.TabIndex = 11;
            mockDataBtn.Text = "فراخوانی از فایل";
            mockDataBtn.UseVisualStyleBackColor = true;
            mockDataBtn.Click += mockDataBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(43, 202);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 14;
            label5.Text = "تاریخ تولد";
            // 
            // birthDateTimePicker
            // 
            birthDateTimePicker.Location = new Point(132, 197);
            birthDateTimePicker.Name = "birthDateTimePicker";
            birthDateTimePicker.Size = new Size(250, 27);
            birthDateTimePicker.TabIndex = 15;
            // 
            // editBtn
            // 
            editBtn.Location = new Point(132, 348);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(250, 29);
            editBtn.TabIndex = 16;
            editBtn.Text = "ویرایش";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += editBtn_Click;
            // 
            // logicalDelBtn
            // 
            logicalDelBtn.Location = new Point(132, 394);
            logicalDelBtn.Name = "logicalDelBtn";
            logicalDelBtn.Size = new Size(250, 29);
            logicalDelBtn.TabIndex = 17;
            logicalDelBtn.Text = "حذف منطقی";
            logicalDelBtn.UseVisualStyleBackColor = true;
            logicalDelBtn.Click += logicalDelBtn_Click;
            // 
            // physicalDelBtn
            // 
            physicalDelBtn.Location = new Point(132, 441);
            physicalDelBtn.Name = "physicalDelBtn";
            physicalDelBtn.Size = new Size(250, 29);
            physicalDelBtn.TabIndex = 18;
            physicalDelBtn.Text = "حذف فیزیکی";
            physicalDelBtn.UseVisualStyleBackColor = true;
            physicalDelBtn.Click += physicalDelBtn_Click;
            // 
            // RegisterUserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1405, 510);
            Controls.Add(physicalDelBtn);
            Controls.Add(logicalDelBtn);
            Controls.Add(editBtn);
            Controls.Add(birthDateTimePicker);
            Controls.Add(label5);
            Controls.Add(mockDataBtn);
            Controls.Add(userDataGridView);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(userCreationBtn);
            Controls.Add(userSearchBtn);
            Controls.Add(nationalCodeTextBox);
            Controls.Add(mobileNumberTextBox);
            Controls.Add(lastNameTextBox);
            Controls.Add(firstNameTextBox);
            Name = "RegisterUserForm";
            Text = "RegisterUserForm";
            ((System.ComponentModel.ISupportInitialize)userDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private TextBox mobileNumberTextBox;
        private TextBox nationalCodeTextBox;
        private Button userSearchBtn;
        private Button userCreationBtn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView userDataGridView;
        private Button mockDataBtn;
        private Label label5;
        private DateTimePicker birthDateTimePicker;
        private Button editBtn;
        private Button logicalDelBtn;
        private Button physicalDelBtn;
    }
}