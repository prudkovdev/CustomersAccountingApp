using System;
using System.Windows.Forms;

namespace CustomersAccountingApp.Forms
{
    public partial class DWCashForm : Form
    {
        private decimal _amount = 0;
        public decimal Amount { get { return _amount; } }

        public DWCashForm()
        {
            InitializeComponent();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void depositButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(amountTB.Text))
            {
                MessageBox.Show("Пустое поле", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                _amount = Convert.ToDecimal(amountTB.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
