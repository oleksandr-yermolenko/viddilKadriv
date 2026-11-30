namespace viddilKadriv
{
    partial class EditProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditProfileForm));
            DateOfBirthPicker = new DateTimePicker();
            label12 = new Label();
            label11 = new Label();
            BenefitsCheckedListBox = new CheckedListBox();
            label10 = new Label();
            GenderComboBox = new ComboBox();
            ExperienceLine = new TextBox();
            label8 = new Label();
            label9 = new Label();
            SalaryLine = new TextBox();
            StatusLine = new TextBox();
            FatherNameLine = new TextBox();
            LastNameLine = new TextBox();
            FirstNameLine = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            SaveEmployeeInfo = new Button();
            Back = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // DateOfBirthPicker
            // 
            DateOfBirthPicker.Location = new Point(416, 324);
            DateOfBirthPicker.Name = "DateOfBirthPicker";
            DateOfBirthPicker.Size = new Size(250, 27);
            DateOfBirthPicker.TabIndex = 87;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label12.Location = new Point(13, 96);
            label12.Name = "label12";
            label12.Size = new Size(255, 41);
            label12.TabIndex = 86;
            label12.Text = "Персональні дані";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label11.Location = new Point(13, 500);
            label11.Name = "label11";
            label11.Size = new Size(237, 41);
            label11.TabIndex = 85;
            label11.Text = "Професійні дані";
            // 
            // BenefitsCheckedListBox
            // 
            BenefitsCheckedListBox.FormattingEnabled = true;
            BenefitsCheckedListBox.Items.AddRange(new object[] { "Інвалідність із зору 1 групи", "Інвалідність з дитинства", "Хворий/а на гіпофізарний нанізм", "Багатодітні мати/батько", "Учасник/ця ліквідації наслідків аварії на Чорнобильській АЕС", "Постраждалий/а від наслідків аварії на Чорнобильській АЕС" });
            BenefitsCheckedListBox.Location = new Point(416, 623);
            BenefitsCheckedListBox.Margin = new Padding(3, 4, 3, 4);
            BenefitsCheckedListBox.Name = "BenefitsCheckedListBox";
            BenefitsCheckedListBox.Size = new Size(463, 136);
            BenefitsCheckedListBox.TabIndex = 84;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 15.75F);
            label10.Location = new Point(416, 173);
            label10.Name = "label10";
            label10.Size = new Size(84, 37);
            label10.TabIndex = 83;
            label10.Text = "Стать";
            // 
            // GenderComboBox
            // 
            GenderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            GenderComboBox.FormattingEnabled = true;
            GenderComboBox.Items.AddRange(new object[] { "Чоловік", "Жінка" });
            GenderComboBox.Location = new Point(416, 217);
            GenderComboBox.Margin = new Padding(3, 4, 3, 4);
            GenderComboBox.Name = "GenderComboBox";
            GenderComboBox.Size = new Size(239, 28);
            GenderComboBox.TabIndex = 82;
            // 
            // ExperienceLine
            // 
            ExperienceLine.Location = new Point(13, 837);
            ExperienceLine.Margin = new Padding(3, 4, 3, 4);
            ExperienceLine.Name = "ExperienceLine";
            ExperienceLine.Size = new Size(239, 27);
            ExperienceLine.TabIndex = 81;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 15.75F);
            label8.Location = new Point(416, 579);
            label8.Name = "label8";
            label8.Size = new Size(273, 37);
            label8.TabIndex = 80;
            label8.Text = "Пільги (за наявності)";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 15.75F);
            label9.Location = new Point(13, 793);
            label9.Name = "label9";
            label9.Size = new Size(378, 37);
            label9.TabIndex = 79;
            label9.Text = "Стаж роботи (кількість років)";
            // 
            // SalaryLine
            // 
            SalaryLine.Location = new Point(13, 728);
            SalaryLine.Margin = new Padding(3, 4, 3, 4);
            SalaryLine.Name = "SalaryLine";
            SalaryLine.PlaceholderText = "12345,25";
            SalaryLine.Size = new Size(234, 27);
            SalaryLine.TabIndex = 78;
            // 
            // StatusLine
            // 
            StatusLine.Location = new Point(13, 623);
            StatusLine.Margin = new Padding(3, 4, 3, 4);
            StatusLine.Name = "StatusLine";
            StatusLine.Size = new Size(234, 27);
            StatusLine.TabIndex = 77;
            // 
            // FatherNameLine
            // 
            FatherNameLine.Location = new Point(13, 436);
            FatherNameLine.Margin = new Padding(3, 4, 3, 4);
            FatherNameLine.Name = "FatherNameLine";
            FatherNameLine.Size = new Size(239, 27);
            FatherNameLine.TabIndex = 76;
            // 
            // LastNameLine
            // 
            LastNameLine.Location = new Point(13, 217);
            LastNameLine.Margin = new Padding(3, 4, 3, 4);
            LastNameLine.Name = "LastNameLine";
            LastNameLine.Size = new Size(234, 27);
            LastNameLine.TabIndex = 75;
            // 
            // FirstNameLine
            // 
            FirstNameLine.Location = new Point(13, 324);
            FirstNameLine.Margin = new Padding(3, 4, 3, 4);
            FirstNameLine.Name = "FirstNameLine";
            FirstNameLine.Size = new Size(234, 27);
            FirstNameLine.TabIndex = 74;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F);
            label7.Location = new Point(13, 684);
            label7.Name = "label7";
            label7.Size = new Size(309, 37);
            label7.TabIndex = 73;
            label7.Text = "Заробітна плата (у грн.)";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F);
            label6.Location = new Point(13, 579);
            label6.Name = "label6";
            label6.Size = new Size(107, 37);
            label6.TabIndex = 72;
            label6.Text = "Посада";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F);
            label5.Location = new Point(416, 280);
            label5.Name = "label5";
            label5.Size = new Size(239, 37);
            label5.TabIndex = 71;
            label5.Text = "Дата народження";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F);
            label4.Location = new Point(13, 392);
            label4.Name = "label4";
            label4.Size = new Size(164, 37);
            label4.TabIndex = 70;
            label4.Text = "По батькові";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F);
            label3.Location = new Point(13, 173);
            label3.Name = "label3";
            label3.Size = new Size(137, 37);
            label3.TabIndex = 69;
            label3.Text = "Прізвище";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(13, 280);
            label2.Name = "label2";
            label2.Size = new Size(63, 37);
            label2.TabIndex = 68;
            label2.Text = "Ім'я";
            // 
            // SaveEmployeeInfo
            // 
            SaveEmployeeInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            SaveEmployeeInfo.Location = new Point(829, 854);
            SaveEmployeeInfo.Margin = new Padding(3, 4, 3, 4);
            SaveEmployeeInfo.Name = "SaveEmployeeInfo";
            SaveEmployeeInfo.Size = new Size(86, 31);
            SaveEmployeeInfo.TabIndex = 67;
            SaveEmployeeInfo.Text = "Зберегти";
            SaveEmployeeInfo.UseVisualStyleBackColor = true;
            SaveEmployeeInfo.Click += SaveEmployeeInfo_Click;
            // 
            // Back
            // 
            Back.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Back.Location = new Point(732, 854);
            Back.Margin = new Padding(3, 4, 3, 4);
            Back.Name = "Back";
            Back.Size = new Size(86, 31);
            Back.TabIndex = 66;
            Back.Text = "Назад";
            Back.UseVisualStyleBackColor = true;
            Back.Click += Back_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(13, 6);
            label1.Name = "label1";
            label1.Size = new Size(804, 60);
            label1.TabIndex = 65;
            label1.Text = "Редагувати інформацію про робітника";
            // 
            // EditProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 898);
            Controls.Add(DateOfBirthPicker);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(BenefitsCheckedListBox);
            Controls.Add(label10);
            Controls.Add(GenderComboBox);
            Controls.Add(ExperienceLine);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(SalaryLine);
            Controls.Add(StatusLine);
            Controls.Add(FatherNameLine);
            Controls.Add(LastNameLine);
            Controls.Add(FirstNameLine);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(SaveEmployeeInfo);
            Controls.Add(Back);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(945, 945);
            Name = "EditProfileForm";
            Text = "Редагувати інформацію";
            Load += EditProfileForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker DateOfBirthPicker;
        private Label label12;
        private Label label11;
        private CheckedListBox BenefitsCheckedListBox;
        private Label label10;
        private ComboBox GenderComboBox;
        private TextBox ExperienceLine;
        private Label label8;
        private Label label9;
        private TextBox SalaryLine;
        private TextBox StatusLine;
        private TextBox FatherNameLine;
        private TextBox LastNameLine;
        private TextBox FirstNameLine;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button SaveEmployeeInfo;
        private Button Back;
        private Label label1;
    }
}