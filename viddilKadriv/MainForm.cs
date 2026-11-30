using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace viddilKadriv
{
    public partial class MainForm : Form
    {
        private static readonly string[] RequiredColumns =
        {
            "FirstName",
            "LastName",
            "FatherName",
            "DateOfBirth",
            "Gender",
            "Status",
            "Salary",
            "Experience",
            "Benefits",
            "Reason"
        };

        public DataTable employeeTable = new DataTable();
        private DataView? employeeView;
        private readonly ToolStripMenuItem languageToolStripMenuItem;
        private readonly ToolStripMenuItem ukrainianMenuItem;
        private readonly ToolStripMenuItem englishMenuItem;

        public MainForm()
        {
            InitializeComponent();
            employeeDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            employeeDataGrid.MultiSelect = false;
            employeeDataGrid.CellDoubleClick += EmployeeDataGrid_CellDoubleClick;
            searchTextBox.KeyDown += SearchTextBox_KeyDown;

            ukrainianMenuItem = new ToolStripMenuItem("Українська") { Checked = true };
            englishMenuItem = new ToolStripMenuItem("English");
            ukrainianMenuItem.Click += (_, _) => SetLanguage(AppLanguage.Ukrainian);
            englishMenuItem.Click += (_, _) => SetLanguage(AppLanguage.English);

            languageToolStripMenuItem = new ToolStripMenuItem();
            languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ukrainianMenuItem, englishMenuItem });
            menuStrip1.Items.Insert(1, languageToolStripMenuItem);

            ApplyLocalization();
        }

        private void SetLanguage(AppLanguage language)
        {
            if (Localization.CurrentLanguage == language)
            {
                return;
            }

            Localization.CurrentLanguage = language;
            ukrainianMenuItem.Checked = language == AppLanguage.Ukrainian;
            englishMenuItem.Checked = language == AppLanguage.English;

            Localization.TranslateTableData(employeeTable, language);
            ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            Text = Localization.T("AppTitle");
            MainForm_Logo.Text = Localization.T("AppTitle");

            fileToolStripMenuItem.Text = Localization.T("MenuFile");
            newToolStripMenuItem.Text = Localization.T("MenuNew");
            openToolStripMenuItem.Text = Localization.T("MenuOpen");
            saveToolStripMenuItem.Text = Localization.T("MenuSave");
            exitToolStripMenuItem.Text = Localization.T("MenuExit");
            languageToolStripMenuItem.Text = Localization.T("MenuLanguage");
            helpToolStripMenuItem.Text = Localization.T("MenuHelp");
            aboutToolStripMenuItem.Text = Localization.T("MenuAbout");

            Main_AddButton.Text = Localization.T("BtnAdd");
            button2.Text = Localization.T("BtnDelete");
            button3.Text = Localization.T("BtnEdit");
            button4.Text = Localization.T("BtnStaffReduction");
            button5.Text = Localization.T("BtnSearch");
            ResetSearch.Text = Localization.T("BtnResetSearch");

            firstNameDataGridViewTextBoxColumn.HeaderText = Localization.T("ColFirstName");
            lastNameDataGridViewTextBoxColumn.HeaderText = Localization.T("ColLastName");
            fatherNameDataGridViewTextBoxColumn.HeaderText = Localization.T("ColFatherName");
            dateOfBirthDataGridViewTextBoxColumn.HeaderText = Localization.T("ColDateOfBirth");
            genderDataGridViewTextBoxColumn.HeaderText = Localization.T("ColGender");
            statusDataGridViewTextBoxColumn.HeaderText = Localization.T("ColStatus");
            salaryDataGridViewTextBoxColumn.HeaderText = Localization.T("ColSalary");
            experienceDataGridViewTextBoxColumn.HeaderText = Localization.T("ColExperience");
            benefitsDataGridViewTextBoxColumn.HeaderText = Localization.T("ColBenefits");
        }

        private static DataTable CreateEmployeeTable()
        {
            DataTable table = new DataTable();
            foreach (string column in RequiredColumns)
            {
                table.Columns.Add(column, typeof(string));
            }
            return table;
        }

        private static DataTable NormalizeLoadedTable(DataTable rawTable)
        {
            DataTable normalized = CreateEmployeeTable();
            foreach (DataRow sourceRow in rawTable.Rows)
            {
                DataRow targetRow = normalized.NewRow();
                foreach (string column in RequiredColumns)
                {
                    targetRow[column] = rawTable.Columns.Contains(column)
                        ? sourceRow[column]?.ToString() ?? string.Empty
                        : string.Empty;
                }
                normalized.Rows.Add(targetRow);
            }
            Localization.TranslateTableData(normalized, Localization.CurrentLanguage);
            return normalized;
        }

        private static string EscapeLikeValue(string value)
        {
            return value
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]")
                .Replace("'", "''");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            employeeTable = CreateEmployeeTable();
            employeeView = new DataView(employeeTable);
            employeeDataGrid.DataSource = employeeView;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            using AddProfileForm addProfileForm = new AddProfileForm(employeeTable);
            addProfileForm.ShowDialog();
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (employeeDataGrid.CurrentRow != null)
            {
                using EditProfileForm profileForm = new EditProfileForm(employeeDataGrid.CurrentRow, employeeTable);
                profileForm.ShowDialog();
            }
            else
            {
                MessageBox.Show(Localization.T("MsgSelectRowToEdit"), Localization.T("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (employeeDataGrid.CurrentRow?.DataBoundItem is DataRowView rowView)
            {
                DialogResult confirm = MessageBox.Show(
                    Localization.T("MsgConfirmDelete"),
                    Localization.T("ConfirmAction"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    rowView.Delete();
                }
            }
            else
            {
                MessageBox.Show(Localization.T("MsgSelectRowToDelete"), Localization.T("Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EmployeeDataGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditButton_Click(this, EventArgs.Empty);
            }
        }

        private void SearchTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchButton_Click(this, EventArgs.Empty);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                ResetSearch_Click(this, EventArgs.Empty);
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (employeeTable.Rows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    Localization.T("MsgSaveBeforeNew"),
                    Localization.T("ConfirmAction"),
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Cancel)
                {
                    return;
                }

                if (result == DialogResult.Yes && !SaveTableToFile())
                {
                    return;
                }
            }

            employeeTable.Clear();
            searchTextBox.Text = string.Empty;
            if (employeeView != null)
            {
                employeeView.RowFilter = string.Empty;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }

        private bool SaveTableToFile()
        {
            if (employeeTable.Rows.Count == 0)
            {
                MessageBox.Show(Localization.T("MsgTableEmpty"), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            using SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = Localization.T("JsonFilter");
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return false;
            }

            try
            {
                string json = JsonConvert.SerializeObject(employeeTable, Formatting.Indented);
                File.WriteAllText(saveFileDialog.FileName, json);
                MessageBox.Show(Localization.T("MsgFileSaved"), Localization.T("Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(Localization.T("MsgFileSaveError", ex.Message), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void saveToolStripMenuItem_Click(object? obj, EventArgs e)
        {
            SaveTableToFile();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = Localization.T("JsonFilter");
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            if (!File.Exists(openFileDialog.FileName))
            {
                MessageBox.Show(Localization.T("MsgFileNotFound"), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string json = File.ReadAllText(openFileDialog.FileName);
                DataTable? loadedTable = JsonConvert.DeserializeObject<DataTable>(json);
                if (loadedTable == null)
                {
                    MessageBox.Show(Localization.T("MsgFileInvalid"), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                employeeTable = NormalizeLoadedTable(loadedTable);
                employeeView = new DataView(employeeTable);
                employeeDataGrid.DataSource = employeeView;
                searchTextBox.Text = string.Empty;
                MessageBox.Show(Localization.T("MsgDataLoaded"), Localization.T("Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Localization.T("MsgFileOpenError", ex.Message), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void staffReduction_Click(object sender, EventArgs e)
        {
            if (employeeTable.Rows.Count != 0)
            {
                using StaffReductionForm staffReductionForm = new StaffReductionForm(employeeTable);
                staffReductionForm.ShowDialog();
            }
            else
            {
                MessageBox.Show(Localization.T("MsgTableEmpty"), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            if (employeeView == null)
            {
                return;
            }

            string searchText = searchTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show(Localization.T("MsgEnterSearchQuery"), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string escaped = EscapeLikeValue(searchText);
            string filter = $"FirstName LIKE '%{escaped}%' OR " +
                            $"LastName LIKE '%{escaped}%' OR " +
                            $"FatherName LIKE '%{escaped}%' OR " +
                            $"DateOfBirth LIKE '%{escaped}%' OR " +
                            $"Gender LIKE '%{escaped}%' OR " +
                            $"Status LIKE '%{escaped}%' OR " +
                            $"Salary LIKE '%{escaped}%' OR " +
                            $"Experience LIKE '%{escaped}%' OR " +
                            $"Benefits LIKE '%{escaped}%'";
            employeeView.RowFilter = filter;

            if (employeeView.Count == 0)
            {
                MessageBox.Show(Localization.T("MsgNothingFound"), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ResetSearch_Click(object sender, EventArgs e)
        {
            searchTextBox.Text = string.Empty;
            if (employeeView != null)
            {
                employeeView.RowFilter = string.Empty;
            }
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (employeeTable.Rows.Count == 0)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                Localization.T("MsgSaveBeforeExit"),
                Localization.T("ConfirmExit"),
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Information);

            if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
            else if (result == DialogResult.Yes && !SaveTableToFile())
            {
                e.Cancel = true;
            }
        }
    }
}
