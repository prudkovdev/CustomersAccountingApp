using System;
using System.Windows.Forms;

namespace CustomersAccountingApp.Forms
{
    public partial class IndividualSearchForm : Form
    {
        private string _inputText = string.Empty;
        public string InputText { get { return _inputText; } }

        public IndividualSearchForm()
        {
            InitializeComponent();
        }

        private void SeriesAndNumberRB_CheckedChanged(object sender, EventArgs e)
        {
            seriesTB.Enabled = seriesAndNumberRB.Checked;
            numberTB.Enabled = seriesAndNumberRB.Checked;
        }

        private void InnRB_CheckedChanged(object sender, EventArgs e)
        {
            innMTB.Enabled = innRB.Checked;
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (seriesAndNumberRB.Checked)
                {
                    if (seriesTB.Text.Trim() == string.Empty || numberTB.Text.Trim() == string.Empty)
                        throw new Exception("Один или несколько полей пустые");

                    _inputText = $"{seriesTB.Text} {numberTB.Text}";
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

        private void CancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
