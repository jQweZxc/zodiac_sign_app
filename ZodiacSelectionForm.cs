using System;
using System.Windows.Forms;

namespace ZodiacSignApp
{
    public partial class ZodiacSelectionForm : Form
    {
        public string SelectedZodiacSign { get; private set; }

        public ZodiacSelectionForm()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SelectedZodiacSign = cmbZodiacSigns.SelectedItem.ToString();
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