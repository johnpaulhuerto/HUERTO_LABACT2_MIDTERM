namespace HUERTO_LABACT2
{
    partial class HospitalDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            var fileMenu = new System.Windows.Forms.ToolStripMenuItem("File");
            var newPatient = new System.Windows.Forms.ToolStripMenuItem("New Patient");
            newPatient.Click += new System.EventHandler(this.newPatientToolStripMenuItem_Click);
            var newDoctor = new System.Windows.Forms.ToolStripMenuItem("New Doctor");
            newDoctor.Click += new System.EventHandler(this.newDoctorToolStripMenuItem_Click);
            var newBilling = new System.Windows.Forms.ToolStripMenuItem("New Billing");
            newBilling.Click += new System.EventHandler(this.newBillingToolStripMenuItem_Click);
            var exitItem = new System.Windows.Forms.ToolStripMenuItem("Exit");
            exitItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { newPatient, newDoctor, newBilling, new System.Windows.Forms.ToolStripSeparator(), exitItem });

            var windowMenu = new System.Windows.Forms.ToolStripMenuItem("Window");
            var cascade = new System.Windows.Forms.ToolStripMenuItem("Cascade");
            cascade.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);
            var tileH = new System.Windows.Forms.ToolStripMenuItem("Tile Horizontal");
            tileH.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);
            var tileV = new System.Windows.Forms.ToolStripMenuItem("Tile Vertical");
            tileV.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);
            windowMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { cascade, tileH, tileV });

            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileMenu, windowMenu });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";

            // 
            // toolStrip1
            // 
            var toolBtnPatient = new System.Windows.Forms.ToolStripButton();
            toolBtnPatient.Text = "Patient";
            toolBtnPatient.Click += new System.EventHandler(this.toolStripButtonPatient_Click);
            var toolBtnDoctor = new System.Windows.Forms.ToolStripButton();
            toolBtnDoctor.Text = "Doctor";
            toolBtnDoctor.Click += new System.EventHandler(this.toolStripButtonDoctor_Click);
            var toolBtnBilling = new System.Windows.Forms.ToolStripButton();
            toolBtnBilling.Text = "Billing";
            toolBtnBilling.Click += new System.EventHandler(this.toolStripButtonBilling_Click);
            var toolBtnCascade = new System.Windows.Forms.ToolStripButton();
            toolBtnCascade.Text = "Cascade";
            toolBtnCascade.Click += new System.EventHandler(this.toolStripButtonCascade_Click);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolBtnPatient, toolBtnDoctor, toolBtnBilling, new System.Windows.Forms.ToolStripSeparator(), toolBtnCascade });
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);

            // 
            // contextMenuStrip1
            // 
            var ctxOpenPatient = new System.Windows.Forms.ToolStripMenuItem("Open Patient Form");
            ctxOpenPatient.Click += new System.EventHandler(this.contextOpenPatient_Click);
            var ctxOpenDoctor = new System.Windows.Forms.ToolStripMenuItem("Open Doctor Form");
            ctxOpenDoctor.Click += new System.EventHandler(this.contextOpenDoctor_Click);
            var ctxCloseAll = new System.Windows.Forms.ToolStripMenuItem("Close All Windows");
            ctxCloseAll.Click += new System.EventHandler(this.contextCloseAll_Click);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { ctxOpenPatient, ctxOpenDoctor, ctxCloseAll });

            // 
            // HospitalDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "HospitalDashboard";
            this.Text = "Hospital Management - Dashboard";
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

