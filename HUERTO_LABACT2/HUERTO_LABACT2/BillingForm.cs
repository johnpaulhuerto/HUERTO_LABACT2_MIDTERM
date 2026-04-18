using System;
using System.Windows.Forms;

namespace HUERTO_LABACT2
{
    public class BillingForm : Form
    {
        private Label lblPatient;
        private Label lblAmount;
        private Label lblStatus;
        private TextBox txtPatient;
        private TextBox txtAmount;
        private ComboBox cmbStatus;

        public BillingForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Billing";
            this.Width = 350;
            this.Height = 220;

            lblPatient = new Label() { Text = "Patient Name:", Left = 10, Top = 20, Width = 100 };
            txtPatient = new TextBox() { Left = 120, Top = 20, Width = 200 };

            lblAmount = new Label() { Text = "Amount:", Left = 10, Top = 55, Width = 100 };
            txtAmount = new TextBox() { Left = 120, Top = 55, Width = 200 };

            lblStatus = new Label() { Text = "Payment Status:", Left = 10, Top = 90, Width = 100 };
            cmbStatus = new ComboBox() { Left = 120, Top = 90, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Paid", "Unpaid" });
            cmbStatus.SelectedIndex = 0;

            this.Controls.AddRange(new Control[] { lblPatient, txtPatient, lblAmount, txtAmount, lblStatus, cmbStatus });
        }
    }
}
