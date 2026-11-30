using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace viddilKadriv
{
    public partial class AddProfileForm : Form
    {
        private readonly DataTable employeeTable;

        public AddProfileForm(DataTable employeeTable)
        {
            InitializeComponent();
            this.employeeTable = employeeTable;
            AcceptButton = SaveEmployeeInfo;
            CancelButton = Back;
            ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            Text = Localization.T("AddFormTitle");
            label1.Text = Localization.T("AddFormHeader");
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
            foreach (DataRow row in employeeTable.Rows)
            {
                if (row["FirstName"]?.ToString() == firstName &&
                    row["LastName"]?.ToString() == lastName &&
                    row["FatherName"]?.ToString() == fatherName &&
                    row["DateOfBirth"]?.ToString() == dateOfBirth)
                {
                    MessageBox.Show(Localization.T("MsgEmployeeExists"));
                    return;
                }
            }

            string benefits = BenefitsCheckedListBox.CheckedItems.Count == 0
                ? Localization.T("None")
                : string.Join(", ", BenefitsCheckedListBox.CheckedItems.Cast<string>());

            string formattedSalary = salary.ToString("N2");
            employeeTable.Rows.Add(
                firstName,
                lastName,
                fatherName,
                dateOfBirth,
                GenderComboBox.SelectedItem.ToString(),
                status,
                formattedSalary,
                experience.ToString(),
                benefits,
                string.Empty);

            MessageBox.Show(Localization.T("MsgInfoSaved"));
            Close();
        }
    }
}
