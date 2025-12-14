using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZodiacSignApp
{
    public partial class AllZodiacFactsForm : Form
    {
        public AllZodiacFactsForm()
        {
            InitializeComponent();
            LoadAllFacts();
        }

        private void LoadAllFacts()
        {
            string[] zodiacSigns = { "Овен", "Телец", "Близнецы", "Рак", "Лев", "Дева",
                                   "Весы", "Скорпион", "Стрелец", "Козерог", "Водолей", "Рыбы" };

            int y = 10;
            foreach (var sign in zodiacSigns)
            {
                GroupBox groupBox = new GroupBox();
                groupBox.Text = sign;
                groupBox.Location = new Point(10, y);
                groupBox.Size = new Size(360, 70);

                Label lblFact = new Label();
                lblFact.Text = Person.GetZodiacFact(sign);
                lblFact.Location = new Point(10, 20);
                lblFact.Size = new Size(340, 40);
                lblFact.Font = new Font("Microsoft Sans Serif", 9F);

                groupBox.Controls.Add(lblFact);
                this.Controls.Add(groupBox);

                y += 75;
            }

            Button btnClose = new Button();
            btnClose.Text = "Закрыть";
            btnClose.Location = new Point(150, y + 10);
            btnClose.Size = new Size(80, 30);
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            this.ClientSize = new Size(400, y + 50);
        }
    }
}