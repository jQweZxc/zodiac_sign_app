using ZodiacSignApp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ZodiacSignApp
{
    public partial class MainForm : Form
    {
        private List<Person> people = new List<Person>();
        private string currentFilePath = string.Empty;

        public MainForm()
        {
            InitializeComponent();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dataGridView.AutoGenerateColumns = false;
            dataGridView.Columns.Clear();

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Фамилия",
                DataPropertyName = "LastName",
                Width = 100
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Имя",
                DataPropertyName = "FirstName",
                Width = 100
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Отчество",
                DataPropertyName = "MiddleName",
                Width = 100
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Дата рождения",
                DataPropertyName = "BirthDate",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd.MM.yyyy" }
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Знак зодиака",
                DataPropertyName = "ZodiacSign",
                Width = 100
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditPersonForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                people.Add(addForm.Person);
                UpdateDataGridView(people);
                MessageBox.Show("Запись добавлена успешно!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedPerson = dataGridView.SelectedRows[0].DataBoundItem as Person;
            if (selectedPerson != null)
            {
                var editForm = new AddEditPersonForm(selectedPerson);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    UpdateDataGridView(people);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var selectedPerson = dataGridView.SelectedRows[0].DataBoundItem as Person;
                people.Remove(selectedPerson);
                UpdateDataGridView(people);
            }
        }

        private void UpdateDataGridView(List<Person> data)
        {
            dataGridView.DataSource = null;
            dataGridView.DataSource = data;
            lblCount.Text = $"Количество записей: {data.Count}";
        }

        private void btnFindByZodiac_Click(object sender, EventArgs e)
        {
            string zodiac = txtZodiacSign.Text.Trim();
            if (string.IsNullOrEmpty(zodiac))
            {
                MessageBox.Show("Введите знак зодиака", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var filtered = people.Where(p =>
                p.ZodiacSign.Equals(zodiac, StringComparison.OrdinalIgnoreCase)).ToList();

            if (filtered.Count == 0)
            {
                MessageBox.Show($"Люди со знаком зодиака '{zodiac}' не найдены", "Результат",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateDataGridView(people);
            }
            else
            {
                UpdateDataGridView(filtered);
            }
        }

        private void btnFindByLastName_Click(object sender, EventArgs e)
        {
            string lastName = txtLastName.Text.Trim();
            if (string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Введите фамилию", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var filtered = people.Where(p =>
                p.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (filtered.Count == 0)
            {
                MessageBox.Show($"Человек с фамилией '{lastName}' не найден", "Результат",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateDataGridView(people);
            }
            else
            {
                UpdateDataGridView(filtered);
            }
        }

        private void btnFindByMonth_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMonth.Text, out int month))
            {
                if (month >= 1 && month <= 12)
                {
                    var filtered = people.Where(p => p.BirthDate.Month == month).ToList();

                    if (filtered.Count == 0)
                    {
                        MessageBox.Show($"Люди, родившиеся в месяце {month}, не найдены", "Результат",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UpdateDataGridView(people);
                    }
                    else
                    {
                        UpdateDataGridView(filtered);
                    }
                }
                else
                {
                    MessageBox.Show("Месяц должен быть от 1 до 12", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Введите корректный номер месяца", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSortByLastName_Click(object sender, EventArgs e)
        {
            SelectionSort(people, p => p.LastName);
            UpdateDataGridView(people);
        }

        private void btnSortByBirthDate_Click(object sender, EventArgs e)
        {
            SelectionSort(people, p => p.BirthDate);
            UpdateDataGridView(people);
        }

        private void btnSortByZodiac_Click(object sender, EventArgs e)
        {
            SelectionSort(people, p => p.ZodiacSign);
            UpdateDataGridView(people);
        }

        private void SelectionSort<T, TKey>(List<T> list, Func<T, TKey> keySelector) where TKey : IComparable
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < list.Count; j++)
                {
                    if (keySelector(list[j]).CompareTo(keySelector(list[minIndex])) < 0)
                    {
                        minIndex = j;
                    }
                }
                if (minIndex != i)
                {
                    T temp = list[i];
                    list[i] = list[minIndex];
                    list[minIndex] = temp;
                }
            }
        }

        private void btnLoadFromFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                openFileDialog.Title = "Загрузить данные из файла";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LoadFromFile(openFileDialog.FileName);
                        currentFilePath = openFileDialog.FileName;
                        MessageBox.Show("Данные загружены успешно!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                saveFileDialog.Title = "Сохранить данные в файл";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        SaveToFile(saveFileDialog.FileName);
                        currentFilePath = saveFileDialog.FileName;
                        MessageBox.Show("Данные сохранены успешно!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadFromFile(string filePath)
        {
            people.Clear();
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length == 4)
                {
                    DateTime birthDate;
                    if (DateTime.TryParse(parts[3], out birthDate))
                    {
                        var person = new Person(parts[0], parts[1], parts[2], birthDate);
                        people.Add(person);
                    }
                }
            }

            UpdateDataGridView(people);
        }

        private void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var person in people)
                {
                    writer.WriteLine($"{person.LastName};{person.FirstName};{person.MiddleName};{person.BirthDate:dd.MM.yyyy}");
                }
            }
        }

        private void btnShowFact_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                // Если не выбрана строка, покажем форму выбора знака
                var zodiacForm = new ZodiacSelectionForm();
                if (zodiacForm.ShowDialog() == DialogResult.OK)
                {
                    var factForm = new ZodiacFactsForm(zodiacForm.SelectedZodiacSign);
                    factForm.ShowDialog();
                }
            }
            else
            {
                // Если выбрана строка, покажем факт о человеке
                var selectedPerson = dataGridView.SelectedRows[0].DataBoundItem as Person;
                if (selectedPerson != null)
                {
                    var factForm = new ZodiacFactsForm(selectedPerson.ZodiacSign);
                    factForm.ShowDialog();
                }
            }
        }

        private void btnShowAllFacts_Click(object sender, EventArgs e)
        {
            var allFactsForm = new AllZodiacFactsForm();
            allFactsForm.ShowDialog();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            UpdateDataGridView(people);
        }
    }
}