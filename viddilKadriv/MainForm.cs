using System;
using System.Data;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Newtonsoft.Json;

namespace viddilKadriv
{
    public partial class MainForm : Form
    {
        public DataTable employeeTable = new DataTable();
        private DataView employeeView;
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            employeeTable.Columns.Add("FirstName");
            employeeTable.Columns.Add("LastName");
            employeeTable.Columns.Add("FatherName");
            employeeTable.Columns.Add("DateOfBirth");
            employeeTable.Columns.Add("Gender");
            employeeTable.Columns.Add("Status");
            employeeTable.Columns.Add("Salary");
            employeeTable.Columns.Add("Experience");
            employeeTable.Columns.Add("Benefits");
            employeeTable.Columns.Add("Reason");

            employeeView = new DataView(employeeTable);
            employeeDataGrid.DataSource = employeeView;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            AddProfileForm addProfileForm = new AddProfileForm(employeeTable);
            addProfileForm.ShowDialog();
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (employeeDataGrid.CurrentCell != null)
            {
                DataGridViewRow row = employeeDataGrid.Rows[employeeDataGrid.CurrentCell.RowIndex];
                EditProfileForm profileForm = new EditProfileForm(row, employeeTable);
                profileForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Рядок для редагування не обрано", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (employeeDataGrid.CurrentCell != null)
            {
                employeeDataGrid.Rows.RemoveAt(employeeDataGrid.CurrentCell.RowIndex);
            }
            else
            {
                MessageBox.Show("Рядок для видалення не обрано", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult New;
            New = MessageBox.Show("Зберегти список?", "Підтвердіть вихід", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (New == DialogResult.Yes)
            {
                saveToolStripMenuItem_Click(sender, e);
                employeeTable.Clear();
            }
            else
            {
                employeeTable.Clear();
            }

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (employeeTable.Rows.Count != 0)
            {
                DialogResult Exit;

                Exit = MessageBox.Show("Зберегти список?", "Підтвердіть вихід", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (Exit == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(sender, e);
                    Application.Exit();
                }
                else
                {
                    Application.Exit();
                }
            }
            else
            {
                Application.Exit();
            }
        }

        private void aboutToolStripMenuItem_Click(Object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }

        private void saveToolStripMenuItem_Click(object obj, EventArgs e)
        {
            if (employeeTable.Rows.Count == 0)
            {
                MessageBox.Show("Ваша таблиця пуста", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JSON файли (*.json)|*.json|Усі файли (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string json = JsonConvert.SerializeObject(employeeTable);
                File.WriteAllText(saveFileDialog.FileName, json);
                MessageBox.Show("Файл успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JSON файли (*.json)|*.json|Усі файли (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(openFileDialog.FileName))
                {
                    string json = File.ReadAllText(openFileDialog.FileName);
                    employeeTable = JsonConvert.DeserializeObject<DataTable>(json);
                    employeeView = new DataView(employeeTable);
                    employeeDataGrid.DataSource = employeeView;
                    MessageBox.Show("Дані завантажено успішно!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Файл не знайдено", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void staffReduction_Click(object sender, EventArgs e)
        {
            if (employeeTable.Rows.Count != 0)
            {
                StaffReductionForm staffReductionForm = new StaffReductionForm(employeeTable);
                staffReductionForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Ваша таблиця пуста", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string searchText = searchTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Введіть запит до поля пошуку", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string filter = $"FirstName LIKE '%{searchText}%' OR " +
                                $"LastName LIKE '%{searchText}%' OR " +
                                $"FatherName LIKE '%{searchText}%' OR " +
                                $"DateOfBirth LIKE '%{searchText}%' OR " +
                                $"Gender LIKE '%{searchText}%' OR " +
                                $"Status LIKE '%{searchText}%' OR " +
                                $"Salary LIKE '%{searchText}%' OR " +
                                $"Experience LIKE '%{searchText}%' OR " +
                                $"Benefits LIKE '%{searchText}%'";
                employeeView.RowFilter = filter;
            }
            if (employeeView.Count == 0)
            {
                MessageBox.Show("За цим запитом нікого не знайдено", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ResetSearch_Click(object sender, EventArgs e)
        {
            searchTextBox.Text = string.Empty;
            employeeView = new DataView(employeeTable);
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (employeeTable.Rows.Count != 0)
            {
                DialogResult Exit;

                Exit = MessageBox.Show("Зберегти список?", "Підтвердіть вихід", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (Exit == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(sender, e);
                }
            }
        }
    }
}
