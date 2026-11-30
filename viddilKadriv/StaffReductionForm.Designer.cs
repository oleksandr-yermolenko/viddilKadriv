namespace viddilKadriv
{
    partial class StaffReductionForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StaffReductionForm));
            label1 = new Label();
            employeeDataGrid = new DataGridView();
            lastNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            fatherNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateOfBirthDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            genderDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            statusDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            salaryDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            experienceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            benefitsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            Reason = new DataGridViewTextBoxColumn();
            employeeBindingSource = new BindingSource(components);
            SaveList = new Button();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            GetOrder = new ToolStripMenuItem();
            GetMessage = new ToolStripMenuItem();
            toolStripSeparator = new ToolStripSeparator();
            ((System.ComponentModel.ISupportInitialize)employeeDataGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)employeeBindingSource).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(14, 42);
            label1.Name = "label1";
            label1.Size = new Size(650, 60);
            label1.TabIndex = 0;
            label1.Text = "Скорочення штату працівників";
            // 
            // employeeDataGrid
            // 
            employeeDataGrid.AllowUserToAddRows = false;
            employeeDataGrid.AllowUserToDeleteRows = false;
            employeeDataGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            employeeDataGrid.AutoGenerateColumns = false;
            employeeDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            employeeDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            employeeDataGrid.Columns.AddRange(new DataGridViewColumn[] { lastNameDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, fatherNameDataGridViewTextBoxColumn, dateOfBirthDataGridViewTextBoxColumn, genderDataGridViewTextBoxColumn, statusDataGridViewTextBoxColumn, salaryDataGridViewTextBoxColumn, experienceDataGridViewTextBoxColumn, benefitsDataGridViewTextBoxColumn, Reason });
            employeeDataGrid.DataSource = employeeBindingSource;
            employeeDataGrid.Location = new Point(14, 121);
            employeeDataGrid.Margin = new Padding(3, 4, 3, 4);
            employeeDataGrid.Name = "employeeDataGrid";
            employeeDataGrid.ReadOnly = true;
            employeeDataGrid.RowHeadersWidth = 51;
            employeeDataGrid.Size = new Size(1189, 551);
            employeeDataGrid.TabIndex = 1;
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            lastNameDataGridViewTextBoxColumn.HeaderText = "Прізвище";
            lastNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            lastNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn.HeaderText = "Ім'я";
            firstNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            firstNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // fatherNameDataGridViewTextBoxColumn
            // 
            fatherNameDataGridViewTextBoxColumn.DataPropertyName = "FatherName";
            fatherNameDataGridViewTextBoxColumn.HeaderText = "По батькові";
            fatherNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            fatherNameDataGridViewTextBoxColumn.Name = "fatherNameDataGridViewTextBoxColumn";
            fatherNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dateOfBirthDataGridViewTextBoxColumn
            // 
            dateOfBirthDataGridViewTextBoxColumn.DataPropertyName = "DateOfBirth";
            dateOfBirthDataGridViewTextBoxColumn.HeaderText = "Дата народження";
            dateOfBirthDataGridViewTextBoxColumn.MinimumWidth = 6;
            dateOfBirthDataGridViewTextBoxColumn.Name = "dateOfBirthDataGridViewTextBoxColumn";
            dateOfBirthDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // genderDataGridViewTextBoxColumn
            // 
            genderDataGridViewTextBoxColumn.DataPropertyName = "Gender";
            genderDataGridViewTextBoxColumn.HeaderText = "Стать";
            genderDataGridViewTextBoxColumn.MinimumWidth = 6;
            genderDataGridViewTextBoxColumn.Name = "genderDataGridViewTextBoxColumn";
            genderDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            statusDataGridViewTextBoxColumn.HeaderText = "Посада";
            statusDataGridViewTextBoxColumn.MinimumWidth = 6;
            statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            statusDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // salaryDataGridViewTextBoxColumn
            // 
            salaryDataGridViewTextBoxColumn.DataPropertyName = "Salary";
            salaryDataGridViewTextBoxColumn.HeaderText = "Заробітна плата";
            salaryDataGridViewTextBoxColumn.MinimumWidth = 6;
            salaryDataGridViewTextBoxColumn.Name = "salaryDataGridViewTextBoxColumn";
            salaryDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // experienceDataGridViewTextBoxColumn
            // 
            experienceDataGridViewTextBoxColumn.DataPropertyName = "Experience";
            experienceDataGridViewTextBoxColumn.HeaderText = "Стаж роботи";
            experienceDataGridViewTextBoxColumn.MinimumWidth = 6;
            experienceDataGridViewTextBoxColumn.Name = "experienceDataGridViewTextBoxColumn";
            experienceDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // benefitsDataGridViewTextBoxColumn
            // 
            benefitsDataGridViewTextBoxColumn.DataPropertyName = "Benefits";
            benefitsDataGridViewTextBoxColumn.HeaderText = "Пільги";
            benefitsDataGridViewTextBoxColumn.MinimumWidth = 6;
            benefitsDataGridViewTextBoxColumn.Name = "benefitsDataGridViewTextBoxColumn";
            benefitsDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // Reason
            // 
            Reason.DataPropertyName = "Reason";
            Reason.HeaderText = "Підстави для скорочення";
            Reason.MinimumWidth = 6;
            Reason.Name = "Reason";
            Reason.ReadOnly = true;
            // 
            // employeeBindingSource
            // 
            employeeBindingSource.DataSource = typeof(Employee);
            // 
            // SaveList
            // 
            SaveList.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SaveList.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SaveList.Location = new Point(1002, 42);
            SaveList.Name = "SaveList";
            SaveList.Size = new Size(201, 72);
            SaveList.TabIndex = 2;
            SaveList.Text = "Зберегти список";
            SaveList.UseVisualStyleBackColor = true;
            SaveList.Click += SaveListButton_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1217, 28);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { GetOrder, GetMessage, toolStripSeparator });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(89, 24);
            fileToolStripMenuItem.Text = "Шаблони";
            // 
            // GetOrder
            // 
            GetOrder.ImageTransparentColor = Color.Magenta;
            GetOrder.Name = "GetOrder";
            GetOrder.Size = new Size(194, 26);
            GetOrder.Text = "Наказ";
            GetOrder.Click += GetOrder_Click;
            // 
            // GetMessage
            // 
            GetMessage.ImageTransparentColor = Color.Magenta;
            GetMessage.Name = "GetMessage";
            GetMessage.Size = new Size(194, 26);
            GetMessage.Text = "Повідомлення";
            GetMessage.Click += GetMessage_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(191, 6);
            // 
            // StaffReductionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1217, 688);
            Controls.Add(SaveList);
            Controls.Add(employeeDataGrid);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "StaffReductionForm";
            Text = "Скорочення штату";
            Load += StaffReductionForm_Load;
            ((System.ComponentModel.ISupportInitialize)employeeDataGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)employeeBindingSource).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView employeeDataGrid;
        private BindingSource employeeBindingSource;
        private DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fatherNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateOfBirthDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn genderDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn salaryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn experienceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn benefitsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Reason;
        private Button SaveList;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem GetOrder;
        private ToolStripMenuItem GetMessage;
        private ToolStripSeparator toolStripSeparator;
    }
}