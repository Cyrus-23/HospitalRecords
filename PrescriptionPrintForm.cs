using System;
using System.Windows.Forms;

namespace Voltes
{
    public partial class PrescriptionPrintForm : Form
    {
        public PrescriptionPrintForm(string prescriptionText)
        {
            InitializeComponent();
            txtPrescription.Text = prescriptionText;
        }

        public PrescriptionPrintForm()
        {
            InitializeComponent();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Implement actual printing logic here
            MessageBox.Show("Sending to printer...\n\n(Printing functionality would be implemented here)",
                          "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}