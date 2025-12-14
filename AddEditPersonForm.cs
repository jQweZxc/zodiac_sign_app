using System;
using System.Windows.Forms;

namespace ZodiacSignApp
{
    public partial class AddEditPersonForm : Form
    {
        public Person Person { get; private set; }
        private bool isEditMode = false;

        public AddEditPersonForm()
        {
            InitializeComponent();
            this.Text = "Добавить запись";
            UpdateZodiacSignLabel();
        }

        public AddEditPersonForm(Person person) : this()
        {
            Person = person;
            isEditMode = true;
            this.Text = "Редактировать запись";

            txtLastName.Text = person.LastName;
            txtFirstName.Text = person.FirstName;
            txtMiddleName.Text = person.MiddleName;
            dtpBirthDate.Value = person.BirthDate;
            UpdateZodiacSignLabel();
        }

        private void UpdateZodiacSignLabel()
        {
            Person tempPerson = new Person("", "", "", dtpBirthDate.Value);
            lblZodiacSign.Text = $"Знак зодиака: {tempPerson.ZodiacSign}";
        }

        private void dtpBirthDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateZodiacSignLabel();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtMiddleName.Text))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dtpBirthDate.Value > DateTime.Now)
            {
                MessageBox.Show("Дата рождения не может быть в будущем", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isEditMode && Person != null)
            {
                Person.LastName = txtLastName.Text;
                Person.FirstName = txtFirstName.Text;
                Person.MiddleName = txtMiddleName.Text;
                Person.BirthDate = dtpBirthDate.Value;
                UpdateZodiacSignLabel();
            }
            else
            {
                Person = new Person(
                    txtLastName.Text,
                    txtFirstName.Text,
                    txtMiddleName.Text,
                    dtpBirthDate.Value);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}