namespace EmployeeIteratorApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListView listViewEmployees;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.ComboBox cmbPrimary;
        private System.Windows.Forms.ComboBox cmbSecondary;
        private System.Windows.Forms.CheckBox chkPrimaryAsc;
        private System.Windows.Forms.CheckBox chkSecondaryAsc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listViewEmployees = new System.Windows.Forms.ListView();
            this.btnSort = new System.Windows.Forms.Button();
            this.cmbPrimary = new System.Windows.Forms.ComboBox();
            this.cmbSecondary = new System.Windows.Forms.ComboBox();
            this.chkPrimaryAsc = new System.Windows.Forms.CheckBox();
            this.chkSecondaryAsc = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // listViewEmployees
            // 
            this.listViewEmployees.FullRowSelect = true;
            this.listViewEmployees.GridLines = true;
            this.listViewEmployees.HideSelection = false;
            this.listViewEmployees.Location = new System.Drawing.Point(12, 12);
            this.listViewEmployees.Name = "listViewEmployees";
            this.listViewEmployees.Size = new System.Drawing.Size(560, 300);
            this.listViewEmployees.TabIndex = 0;
            this.listViewEmployees.View = System.Windows.Forms.View.Details;
            this.listViewEmployees.Columns.Add("Full Name", 150);
            this.listViewEmployees.Columns.Add("Age", 50);
            this.listViewEmployees.Columns.Add("Salary", 80);
            this.listViewEmployees.Columns.Add("Employment Type", 150);
            // 
            // cmbPrimary
            // 
            this.cmbPrimary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrimary.Items.AddRange(new object[] { "FullName", "Age", "Salary" });
            this.cmbPrimary.Location = new System.Drawing.Point(12, 330);
            this.cmbPrimary.Name = "cmbPrimary";
            this.cmbPrimary.Size = new System.Drawing.Size(121, 24);
            // 
            // cmbSecondary
            // 
            this.cmbSecondary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSecondary.Items.AddRange(new object[] { "FullName", "Age", "Salary" });
            this.cmbSecondary.Location = new System.Drawing.Point(150, 330);
            this.cmbSecondary.Name = "cmbSecondary";
            this.cmbSecondary.Size = new System.Drawing.Size(121, 24);
            // 
            // chkPrimaryAsc
            // 
            this.chkPrimaryAsc.AutoSize = true;
            this.chkPrimaryAsc.Checked = true;
            this.chkPrimaryAsc.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPrimaryAsc.Location = new System.Drawing.Point(12, 360);
            this.chkPrimaryAsc.Name = "chkPrimaryAsc";
            this.chkPrimaryAsc.Size = new System.Drawing.Size(110, 21);
            this.chkPrimaryAsc.Text = "Ascending";
            // 
            // chkSecondaryAsc
            // 
            this.chkSecondaryAsc.AutoSize = true;
            this.chkSecondaryAsc.Checked = true;
            this.chkSecondaryAsc.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSecondaryAsc.Location = new System.Drawing.Point(150, 360);
            this.chkSecondaryAsc.Name = "chkSecondaryAsc";
            this.chkSecondaryAsc.Size = new System.Drawing.Size(110, 21);
            this.chkSecondaryAsc.Text = "Ascending";
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(300, 330);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(100, 50);
            this.btnSort.Text = "Sort";
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(584, 411);
            this.Controls.Add(this.listViewEmployees);
            this.Controls.Add(this.cmbPrimary);
            this.Controls.Add(this.cmbSecondary);
            this.Controls.Add(this.chkPrimaryAsc);
            this.Controls.Add(this.chkSecondaryAsc);
            this.Controls.Add(this.btnSort);
            this.Name = "MainForm";
            this.Text = "Employee Iterator Demo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}