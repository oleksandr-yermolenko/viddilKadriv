using Newtonsoft.Json;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace viddilKadriv
{
    public partial class StaffReductionForm : Form
    {
        private readonly DataTable employeeTable;
        private readonly DataTable filteredTable;

        public StaffReductionForm(DataTable employeeTable)
        {
            InitializeComponent();
            this.employeeTable = employeeTable;
            filteredTable = employeeTable.Clone();
            if (!filteredTable.Columns.Contains("Reason"))
            {
                filteredTable.Columns.Add("Reason", typeof(string));
            }
            employeeDataGrid.DataSource = filteredTable;
            ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            Text = Localization.T("ReductionFormTitle");
            label1.Text = Localization.T("ReductionFormHeader");
            SaveList.Text = Localization.T("BtnSaveList");
            fileToolStripMenuItem.Text = Localization.T("MenuTemplates");
            GetOrder.Text = Localization.T("MenuOrder");
            GetMessage.Text = Localization.T("MenuMessage");

            lastNameDataGridViewTextBoxColumn.HeaderText = Localization.T("ColLastName");
            firstNameDataGridViewTextBoxColumn.HeaderText = Localization.T("ColFirstName");
            fatherNameDataGridViewTextBoxColumn.HeaderText = Localization.T("ColFatherName");
            dateOfBirthDataGridViewTextBoxColumn.HeaderText = Localization.T("ColDateOfBirth");
            genderDataGridViewTextBoxColumn.HeaderText = Localization.T("ColGender");
            statusDataGridViewTextBoxColumn.HeaderText = Localization.T("ColStatus");
            salaryDataGridViewTextBoxColumn.HeaderText = Localization.T("ColSalaryFull");
            experienceDataGridViewTextBoxColumn.HeaderText = Localization.T("ColExperience");
            benefitsDataGridViewTextBoxColumn.HeaderText = Localization.T("ColBenefits");
            Reason.HeaderText = Localization.T("ColReason");
        }

        private void StaffReductionForm_Load(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            filteredTable.Clear();

            foreach (DataRow row in employeeTable.Rows)
            {
                if (!Localization.TryParseDate(row["DateOfBirth"]?.ToString(), out DateTime dateOfBirth))
                {
                    continue;
                }

                if (!int.TryParse(row["Experience"]?.ToString(), out int experience))
                {
                    continue;
                }

                int age = today.Year - dateOfBirth.Year;
                if (dateOfBirth > today.AddYears(-age))
                {
                    age--;
                }

                string genderUk = Localization.TranslateGender(row["Gender"]?.ToString(), AppLanguage.Ukrainian);
                string benefitsUk = Localization.TranslateBenefits(row["Benefits"]?.ToString(), AppLanguage.Ukrainian);

                string? reason = null;
                if (Reduce(age, experience, genderUk, benefitsUk))
                {
                    reason = Localization.T("ReasonRetirement");
                }
                else if (Reduce(age + 3, experience + 3, genderUk, benefitsUk))
                {
                    reason = Localization.T("ReasonPreRetirement");
                }

                if (reason != null)
                {
                    filteredTable.ImportRow(row);
                    filteredTable.Rows[filteredTable.Rows.Count - 1]["Reason"] = reason;
                }
            }

            Localization.TranslateTableData(filteredTable, Localization.CurrentLanguage);
            employeeDataGrid.DataSource = filteredTable;
            if (filteredTable.Rows.Count == 0)
            {
                MessageBox.Show(Localization.T("MsgNoReductionCandidates"), Localization.T("Info"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static bool Reduce(int age, int experience, string gender, string benefits)
        {
            return (age >= 60 && experience >= 30) ||
                   (age >= 63 && experience >= 20 && experience < 30) ||
                   (age >= 65 && experience >= 15 && experience < 20) ||
                   (gender == "Чоловік" && age >= 50 && experience >= 15 && benefits.Contains("Інвалідність")) ||
                   (gender == "Жінка" && age >= 40 && experience >= 10 && benefits.Contains("Інвалідність")) ||
                   (gender == "Чоловік" && age >= 45 && experience >= 20 && benefits.Contains("Хворий/а на гіпофізарний нанізм")) ||
                   (gender == "Жінка" && age >= 40 && experience >= 15 && benefits.Contains("Хворий/а на гіпофізарний нанізм")) ||
                   (gender == "Чоловік" && age >= 55 && experience >= 20 && benefits.Contains("Багатодітні мати/батько")) ||
                   (gender == "Жінка" && age >= 50 && experience >= 15 && benefits.Contains("Багатодітні мати/батько")) ||
                   (gender == "Чоловік" && age >= 55 && experience >= 25 && (benefits.Contains("Учасник/ця ліквідації наслідків аварії на Чорнобильській АЕС") ||
                    benefits.Contains("Постраждалий/а від наслідків аварії на Чорнобильській АЕС"))) ||
                   (gender == "Жінка" && age >= 50 && experience >= 20 && (benefits.Contains("Учасник/ця ліквідації наслідків аварії на Чорнобильській АЕС") ||
                    benefits.Contains("Постраждалий/а від наслідків аварії на Чорнобильській АЕС")));
        }

        private void SaveListButton_Click(object sender, EventArgs e)
        {
            if (filteredTable.Rows.Count == 0)
            {
                MessageBox.Show(Localization.T("MsgTableEmpty"));
                return;
            }

            using SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = Localization.T("JsonFilter");
            saveFileDialog.Title = Localization.T("DialogSaveListTitle");
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = JsonConvert.SerializeObject(filteredTable, Formatting.Indented);
                    File.WriteAllText(saveFileDialog.FileName, json);
                    MessageBox.Show(Localization.T("MsgFileSaved"), Localization.T("Info"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Localization.T("MsgFileSaveError", ex.Message), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void SaveTemplate(string templateFileName, string dialogTitle, string defaultFileName)
        {
            string documentsFolder = Path.Combine(Application.StartupPath, "Documents");
            string templateFilePath = Path.Combine(documentsFolder, templateFileName);
            if (!File.Exists(templateFilePath))
            {
                MessageBox.Show(Localization.T("MsgFileNotFound"), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = Localization.T("WordFilter");
            saveFileDialog.Title = dialogTitle;
            saveFileDialog.FileName = defaultFileName;
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(templateFilePath, saveFileDialog.FileName, true);
                    MessageBox.Show(Localization.T("MsgFileSaved"), Localization.T("Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Localization.T("MsgFileSaveError", ex.Message), Localization.T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GetOrder_Click(object sender, EventArgs e)
        {
            SaveTemplate("Order.docx", Localization.T("DialogOrderTitle"), Localization.T("DefaultOrderFileName"));
        }

        private void GetMessage_Click(object sender, EventArgs e)
        {
            SaveTemplate("Message.docx", Localization.T("DialogMessageTitle"), Localization.T("DefaultMessageFileName"));
        }
    }
}
