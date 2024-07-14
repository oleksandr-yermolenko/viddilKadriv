using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace viddilKadriv
{
    public partial class StaffReductionForm : Form
    {
        DataTable employeeTable;
        DataTable filteredTable;

        public StaffReductionForm(DataTable employeeTable)
        {
            InitializeComponent();
            this.employeeTable = employeeTable;
            employeeDataGrid.DataSource = filteredTable;
        }

        private void StaffReductionForm_Load(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;

            foreach (DataRow row in employeeTable.Rows)
            {
                DateTime dateOfBirth = DateTime.Parse(row["DateOfBirth"].ToString());
                int age = today.Year - dateOfBirth.Year;
                if (dateOfBirth > today.AddYears(-age))
                {
                    age--;
                }
                

                int experience = int.Parse(row["Experience"].ToString());
                string gender = row["Gender"].ToString();
                string benefits = row["Benefits"].ToString();

                if (Reduce(age, experience, gender, benefits))
                {
                    row["Reason"] = "Пенсійний вік";
                    filteredTable.Rows.Add(row);
                }
                else if (Reduce(age + 3, experience + 3, gender, benefits))
                {
                    row["Reason"] = "Передпенсійний вік";
                    filteredTable.Rows.Add(row);
                }
            }

            employeeDataGrid.DataSource = filteredTable;
            if (filteredTable.Rows.Count == 0)
            {
                MessageBox.Show("У таблиці немає працівників для скорочення", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool Reduce(int age, int experience, string gender, string benefits)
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
                MessageBox.Show("Ваша таблиця пуста!");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JSON файли (*.json)|*.json|Усі файли (*.*)|*.*";
            saveFileDialog.Title = "Збереження списку";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string json = JsonConvert.SerializeObject(filteredTable);
                File.WriteAllText(saveFileDialog.FileName, json);
                MessageBox.Show("Файл успішно збережено!", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GetOrder_Click(object sender, EventArgs e)
        {
            string documentsFolder = Path.Combine(Application.StartupPath, "Documents");
            string templateFilePath = Path.Combine(documentsFolder, "Order.docx");
            if (File.Exists(templateFilePath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Word Documents|*.docx|All Files|*.*";
                saveFileDialog.Title = "Збереження зразку наказу про звільнення";
                saveFileDialog.FileName = "Наказ про звільнення зразок.docx";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(templateFilePath, saveFileDialog.FileName, true);
                    MessageBox.Show("Файл успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Файл не знайдено", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetMessage_Click(object sender, EventArgs e)
        {
            string documentsFolder = Path.Combine(Application.StartupPath, "Documents");
            string templateFilePath = Path.Combine(documentsFolder, "Message.docx");
            if (File.Exists(templateFilePath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Word Documents|*.docx|All Files|*.*";
                saveFileDialog.Title = "Збереження зразку повідомлення про скорочення";
                saveFileDialog.FileName = "Повідомлення про скорочення зразок.docx";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(templateFilePath, saveFileDialog.FileName, true);
                    MessageBox.Show("Файл успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Файл не знайдено", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
