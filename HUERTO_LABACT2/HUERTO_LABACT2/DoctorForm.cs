using System;
using System.Windows.Forms;

namespace HUERTO_LABACT2
{
    public class DoctorForm : Form
    {
        private Label lblName;
        private Label lblSpec;
        private TextBox txtName;
        private TextBox txtSpec;

        public DoctorForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Doctor";
            this.Width = 350;
            this.Height = 200;

            lblName = new Label() { Text = "Doctor Name:", Left = 10, Top = 20, Width = 100 };
            txtName = new TextBox() { Left = 120, Top = 20, Width = 200 };

            lblSpec = new Label() { Text = "Specialization:", Left = 10, Top = 55, Width = 100 };
            txtSpec = new TextBox() { Left = 120, Top = 55, Width = 200 };

            this.Controls.AddRange(new Control[] { lblName, txtName, lblSpec, txtSpec });
        }
    }
}
