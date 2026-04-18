using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HUERTO_LABACT2
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void OpenPatientForm()
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void OpenDoctorForm()
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        private void OpenBillingForm()
        {
            BillingForm bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Menu and toolbar event handlers
        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e) => OpenPatientForm();
        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e) => OpenDoctorForm();
        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e) => OpenBillingForm();

        private void toolStripButtonPatient_Click(object sender, EventArgs e) => OpenPatientForm();
        private void toolStripButtonDoctor_Click(object sender, EventArgs e) => OpenDoctorForm();
        private void toolStripButtonBilling_Click(object sender, EventArgs e) => OpenBillingForm();
        private void toolStripButtonCascade_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.Cascade);

        // Context menu
        private void contextOpenPatient_Click(object sender, EventArgs e) => OpenPatientForm();
        private void contextOpenDoctor_Click(object sender, EventArgs e) => OpenDoctorForm();
        private void contextCloseAll_Click(object sender, EventArgs e) => closeAllWindowsToolStripMenuItem_Click(sender, e);
    }
}
