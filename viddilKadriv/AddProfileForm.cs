    using System;
    using System.Data;
    using System.Linq;
    using System.Windows.Forms;

    namespace viddilKadriv
    {
    public partial class AddProfileForm : Form
    {
        DataTable employeeTable;
        public AddProfileForm(DataTable employeeTable)
        {
            InitializeComponent();
            this.employeeTable = employeeTable;
        }

        private void Back_Click(object sender, EventArgs e)
        {
            DialogResult Back = MessageBox.Show("Повернутися назад без збереження результату?", "Підтвердіть дію", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (Back == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void SaveEmployeeInfo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameLine.Text) ||
                string.IsNullOrWhiteSpace(LastNameLine.Text) ||
                string.IsNullOrWhiteSpace(FatherNameLine.Text) ||
                GenderComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(StatusLine.Text) ||
                string.IsNullOrWhiteSpace(SalaryLine.Text) ||
                string.IsNullOrWhiteSpace(ExperienceLine.Text))
            {
                MessageBox.Show("Будь ласка, заповніть всі поля.");
                return;
            }

            if (!decimal.TryParse(SalaryLine.Text, out decimal salary))
            {
                MessageBox.Show("Будь ласка, введіть коректну інформацію про оклад.");
                return;
            }

            if (!int.TryParse(ExperienceLine.Text, out int experience))
            {
                MessageBox.Show("Будь ласка, введіть коректну інформацію про стаж роботи.");
                return;
            }

            string dateOfBirth = DateOfBirthPicker.Value.ToShortDateString();
            foreach (DataRow row in employeeTable.Rows)
            {
                if (row["FirstName"].ToString() == FirstNameLine.Text &&
                    row["LastName"].ToString() == LastNameLine.Text &&
                    row["FatherName"].ToString() == FatherNameLine.Text &&
                    row["DateOfBirth"].ToString() == dateOfBirth)
                {
                    MessageBox.Show("Такий працівник вже існує!");
                    return;
                }
            }
            string benefits;
            if (BenefitsCheckedListBox.CheckedItems.Count == 0)
            {
                benefits = "Відсутні";
            }
            else
            {
                benefits = string.Join(", ", BenefitsCheckedListBox.CheckedItems.Cast<string>());
            }
            string formattedSalary = salary.ToString("N2");
            employeeTable.Rows.Add(FirstNameLine.Text, LastNameLine.Text, FatherNameLine.Text, dateOfBirth, GenderComboBox.SelectedItem.ToString(), StatusLine.Text, formattedSalary, experience.ToString(), benefits);
            MessageBox.Show("Інформацію збережено успішно.");
            this.Close();
        }
    }
}