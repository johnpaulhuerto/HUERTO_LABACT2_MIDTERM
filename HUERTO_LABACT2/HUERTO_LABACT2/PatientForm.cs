using System;
using System.Windows.Forms;

namespace HUERTO_LABACT2
{
    public class PatientForm : Form
    {
        private Label lblName;
        private Label lblAge;
        private Label lblAddress;
        private Label lblDiagnosis;
        private TextBox txtName;
        private NumericUpDown numAge;
        private TextBox txtAddress;
        private TextBox txtDiagnosis;

        public PatientForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Patient";
            this.Width = 400;
            this.Height = 300;

            lblName = new Label() { Text = "Patient Name:", Left = 10, Top = 20, Width = 100 };
            txtName = new TextBox() { Left = 120, Top = 20, Width = 240 };

            lblAge = new Label() { Text = "Age:", Left = 10, Top = 55, Width = 100 };
            numAge = new NumericUpDown() { Left = 120, Top = 50, Width = 80, Minimum = 0, Maximum = 150 };

            lblAddress = new Label() { Text = "Address:", Left = 10, Top = 90, Width = 100 };
            txtAddress = new TextBox() { Left = 120, Top = 90, Width = 240 };

            lblDiagnosis = new Label() { Text = "Diagnosis:", Left = 10, Top = 125, Width = 100 };
            txtDiagnosis = new TextBox() { Left = 120, Top = 125, Width = 240 };

            this.Controls.AddRange(new Control[] { lblName, txtName, lblAge, numAge, lblAddress, txtAddress, lblDiagnosis, txtDiagnosis });
        }
    }
}
