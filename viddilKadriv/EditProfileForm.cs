using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace viddilKadriv
{
    public partial class EditProfileForm : Form
    {
        DataGridViewRow row;
        DataTable employeeTable;
        public EditProfileForm(DataGridViewRow row, DataTable employeeTable)
        {
            InitializeComponent();
            this.row = row;
            this.employeeTable = employeeTable;
        }

        private void EditProfileForm_Load(object sender, EventArgs e)
        {
            {
                FirstNameLine.Text = row.Cells[0].Value?.ToString();
                LastNameLine.Text = row.Cells[1].Value?.ToString();
                FatherNameLine.Text = row.Cells[2].Value?.ToString();
                DateOfBirthPicker.Text = row.Cells[3].Value?.ToString();
                GenderComboBox.SelectedItem = row.Cells[4].Value?.ToString();
                StatusLine.Text = row.Cells[5].Value?.ToString();
                SalaryLine.Text = row.Cells[6].Value?.ToString();
                ExperienceLine.Text = row.Cells[7].Value?.ToString();

                string benefits = row.Cells[8].Value?.ToString();
                if (benefits != "Відсутні")
                {
                    string[] benefitsArray = benefits.Split(new string[] { ", " }, StringSplitOptions.None);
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
        }

        private void Back_Click(object sender, EventArgs e)
        {
            DialogResult Back;
            Back = MessageBox.Show("Повернутися назад без збереження результату?", "Підтвердійть дію", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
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
                MessageBox.Show("Будь ласка,  введіть коректну інформацію про стаж роботи.");
                return;
            }

            if (!int.TryParse(ExperienceLine.Text, out int experience))
            {
                MessageBox.Show("Будь ласка, введіть коректну інформацію про стаж роботи.");
                return;
            }

            row.Cells[0].Value = FirstNameLine.Text;
            row.Cells[1].Value = LastNameLine.Text;
            row.Cells[2].Value = FatherNameLine.Text;
            row.Cells[3].Value = DateOfBirthPicker.Value.ToShortDateString();
            row.Cells[4].Value = GenderComboBox.SelectedItem.ToString();
            row.Cells[5].Value = StatusLine.Text;
            string formattedSalary = salary.ToString("N2");
            row.Cells[6].Value = formattedSalary;
            row.Cells[7].Value = ExperienceLine.Text;
            if (BenefitsCheckedListBox.CheckedItems.Count == 0)
            {
                row.Cells[8].Value = "Відсутні";
            }
            else
            {
                row.Cells[8].Value = string.Join(", ", BenefitsCheckedListBox.CheckedItems.Cast<string>());
            }
            this.Close();
        }
    }
}
