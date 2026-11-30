using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace viddilKadriv
{
    public partial class EditProfileForm : Form
    {
        private readonly DataGridViewRow row;
        private readonly DataTable employeeTable;

        public EditProfileForm(DataGridViewRow row, DataTable employeeTable)
        {
            InitializeComponent();
            this.row = row;
            this.employeeTable = employeeTable;
            AcceptButton = SaveEmployeeInfo;
            CancelButton = Back;
            ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            Text = Localization.T("EditFormTitle");
            label1.Text = Localization.T("EditFormHeader");
            label12.Text = Localization.T("SectionPersonal");
            label11.Text = Localization.T("SectionProfessional");
            label3.Text = Localization.T("ColLastName");
            label2.Text = Localization.T("ColFirstName");
            label4.Text = Localization.T("ColFatherName");
            label10.Text = Localization.T("ColGender");
            label5.Text = Localization.T("ColDateOfBirth");
            label6.Text = Localization.T("ColStatus");
            label7.Text = Localization.T("LabelSalary");
            label9.Text = Localization.T("LabelExperience");
            label8.Text = Localization.T("LabelBenefits");
            Back.Text = Localization.T("BtnBack");
            SaveEmployeeInfo.Text = Localization.T("BtnSave");

            GenderComboBox.Items.Clear();
            GenderComboBox.Items.AddRange(Localization.GetGenderOptions());

            BenefitsCheckedListBox.Items.Clear();
            BenefitsCheckedListBox.Items.AddRange(Localization.GetBenefitOptions());
        }

        private string GetFieldValue(string columnName)
        {
            if (row.DataBoundItem is DataRowView rowView && rowView.Row.Table.Columns.Contains(columnName))
            {
                return rowView[columnName]?.ToString() ?? string.Empty;
            }

            foreach (DataGridViewColumn column in row.DataGridView?.Columns.Cast<DataGridViewColumn>() ?? Enumerable.Empty<DataGridViewColumn>())
            {
                if (column.DataPropertyName == columnName)
                {
                    return row.Cells[column.Index].Value?.ToString() ?? string.Empty;
                }
            }

            return string.Empty;
        }

        private void SetFieldValue(string columnName, string value)
        {
            if (row.DataBoundItem is DataRowView rowView && rowView.Row.Table.Columns.Contains(columnName))
            {
                rowView[columnName] = value;
                return;
            }

            foreach (DataGridViewColumn column in row.DataGridView?.Columns.Cast<DataGridViewColumn>() ?? Enumerable.Empty<DataGridViewColumn>())
            {
                if (column.DataPropertyName == columnName)
                {
                    row.Cells[column.Index].Value = value;
                    return;
                }
            }
        }

        private void EditProfileForm_Load(object sender, EventArgs e)
        {
            FirstNameLine.Text = GetFieldValue("FirstName");
            LastNameLine.Text = GetFieldValue("LastName");
            FatherNameLine.Text = GetFieldValue("FatherName");

            if (Localization.TryParseDate(GetFieldValue("DateOfBirth"), out DateTime dateOfBirth) &&
                dateOfBirth >= DateOfBirthPicker.MinDate &&
                dateOfBirth <= DateOfBirthPicker.MaxDate)
            {
                DateOfBirthPicker.Value = dateOfBirth;
            }

            GenderComboBox.SelectedItem = Localization.TranslateGender(GetFieldValue("Gender"), Localization.CurrentLanguage);
            StatusLine.Text = GetFieldValue("Status");
            SalaryLine.Text = GetFieldValue("Salary");
            ExperienceLine.Text = GetFieldValue("Experience");

            string benefits = Localization.TranslateBenefits(GetFieldValue("Benefits"), Localization.CurrentLanguage);
            if (!string.IsNullOrWhiteSpace(benefits) && benefits != Localization.T("None"))
            {
                string[] benefitsArray = benefits.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string benefit in benefitsArray)
                {
                    int index = BenefitsCheckedListBox.Items.IndexOf(benefit);
                    if (index != -1)
                    {
                        BenefitsCheckedListBox.SetItemChecked(index, true);
                    }
                }
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            DialogResult back = MessageBox.Show(
                Localization.T("MsgDiscardChanges"),
                Localization.T("ConfirmAction"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);
            if (back == DialogResult.Yes)
            {
                Close();
            }
        }

        private void SaveEmployeeInfo_Click(object sender, EventArgs e)
        {
            string firstName = FirstNameLine.Text.Trim();
            string lastName = LastNameLine.Text.Trim();
            string fatherName = FatherNameLine.Text.Trim();
            string status = StatusLine.Text.Trim();
            string salaryText = SalaryLine.Text.Trim();
            string experienceText = ExperienceLine.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(fatherName) ||
                GenderComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(status) ||
                string.IsNullOrWhiteSpace(salaryText) ||
                string.IsNullOrWhiteSpace(experienceText))
            {
                MessageBox.Show(Localization.T("MsgFillAllFields"));
                return;
            }

            if (DateOfBirthPicker.Value.Date > DateTime.Today)
            {
                MessageBox.Show(Localization.T("MsgFutureDob"));
                return;
            }

            if (!decimal.TryParse(salaryText, out decimal salary) || salary < 0)
            {
                MessageBox.Show(Localization.T("MsgInvalidSalary"));
                return;
            }

            if (!int.TryParse(experienceText, out int experience) || experience < 0)
            {
                MessageBox.Show(Localization.T("MsgInvalidExperience"));
                return;
            }

            string dateOfBirth = DateOfBirthPicker.Value.ToShortDateString();
            DataRow? currentDataRow = (row.DataBoundItem as DataRowView)?.Row;
            foreach (DataRow existingRow in employeeTable.Rows)
            {
                if (ReferenceEquals(existingRow, currentDataRow))
                {
                    continue;
                }

                if (existingRow["FirstName"]?.ToString() == firstName &&
                    existingRow["LastName"]?.ToString() == lastName &&
                    existingRow["FatherName"]?.ToString() == fatherName &&
                    existingRow["DateOfBirth"]?.ToString() == dateOfBirth)
                {
                    MessageBox.Show(Localization.T("MsgEmployeeExists"));
                    return;
                }
            }

            SetFieldValue("FirstName", firstName);
            SetFieldValue("LastName", lastName);
            SetFieldValue("FatherName", fatherName);
            SetFieldValue("DateOfBirth", dateOfBirth);
            SetFieldValue("Gender", GenderComboBox.SelectedItem.ToString() ?? string.Empty);
            SetFieldValue("Status", status);
            SetFieldValue("Salary", salary.ToString("N2"));
            SetFieldValue("Experience", experience.ToString());
            SetFieldValue("Benefits", BenefitsCheckedListBox.CheckedItems.Count == 0
                ? Localization.T("None")
                : string.Join(", ", BenefitsCheckedListBox.CheckedItems.Cast<string>()));

            if (row.DataBoundItem is DataRowView rowView)
            {
                rowView.EndEdit();
            }

            Close();
        }
    }
}
