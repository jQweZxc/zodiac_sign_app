using System;
using System.Windows.Forms;

namespace ZodiacSignApp
{
    public partial class ZodiacFactsForm : Form
    {
        private string zodiacSign;

        public ZodiacFactsForm(string zodiacSign)
        {
            InitializeComponent();
            this.zodiacSign = zodiacSign;
            LoadFact();
        }

        private void LoadFact()
        {
            this.Text = $"Факт о знаке: {zodiacSign}";
            lblZodiacSign.Text = $"Знак зодиака: {zodiacSign}";
            txtFact.Text = Person.GetZodiacFact(zodiacSign);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}