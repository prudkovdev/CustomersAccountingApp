using System;
using System.Windows.Forms;

namespace CustomersAccountingApp.Forms
{
    public partial class CompanySearchForm : Form
    {
        private string _inputText = string.Empty;
        public string InputText { get { return _inputText; } }

        public CompanySearchForm()
        {
            InitializeComponent();
        }

        private void ogrnRB_CheckedChanged(object sender, System.EventArgs e)
        {
            ogrnMTB.Enabled = ogrnRB.Checked;
        }

        private void innRB_CheckedChanged(object sender, System.EventArgs e)
        {
            innMTB.Enabled = innRB.Checked;
        }

        private void searchButton_Click(object sender, System.EventArgs e)
        {
            try
            {
                if (ogrnRB.Checked)
                {
                    if (ogrnMTB.Text.Trim() == string.Empty)
                        throw new Exception("Пустое поле ввода");

                    _inputText = ogrnMTB.Text;
                }
                else
                {
                    if (innMTB.Text.Trim() == string.Empty)
                        throw new Exception("Пустое поле ввода");

                    _inputText = innMTB.Text;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
