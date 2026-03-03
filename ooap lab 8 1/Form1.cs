using System;
using System.Windows.Forms;

namespace EmployeeIteratorApp
{
    public partial class MainForm : Form
    {
        private EmployeeCollection employees = new EmployeeCollection();

        public MainForm()
        {
            InitializeComponent();
            InitializeEmployees();
            LoadEmployeesToListView(employees);
            cmbPrimary.SelectedIndex = 0;
            cmbSecondary.SelectedIndex = 1;
        }

        private void InitializeEmployees()
        {
            employees.Add(new SelfEmployed("Ivan", "Ivanov", 30, 2000));
            employees.Add(new SalariedEmployee("Olena", "Petrenko", 40, 3000));
            employees.Add(new Unemployed("Mykola", "Shevchenko", 28));
            employees.Add(new SalariedEmployee("Kateryna", "Bondar", 25, 2500));
            employees.Add(new SelfEmployed("Andriy", "Kovalenko", 35, 1800));
            employees.Add(new Unemployed("Svitlana", "Tkachenko", 32));
            employees.Add(new SalariedEmployee("Oleh", "Marchenko", 50, 4000));
            employees.Add(new SelfEmployed("Nataliya", "Hrytsenko", 29, 2200));
            employees.Add(new Unemployed("Dmytro", "Kravchenko", 45));
            employees.Add(new SalariedEmployee("Iryna", "Melnyk", 38, 2700));
        }

        private void LoadEmployeesToListView(EmployeeCollection collection)
        {
            listViewEmployees.Items.Clear();
            foreach (var emp in collection)
            {
                var item = new ListViewItem(emp.FullName);
                item.SubItems.Add(emp.Age.ToString());
                item.SubItems.Add(emp.Salary.ToString("C"));
                item.SubItems.Add(emp.EmploymentType);
                listViewEmployees.Items.Add(item);
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            var primary = cmbPrimary.SelectedItem.ToString();
            var secondary = cmbSecondary.SelectedItem.ToString();
            var asc1 = chkPrimaryAsc.Checked;
            var asc2 = chkSecondaryAsc.Checked;

            var sorted = employees.GetSorted(primary, secondary, asc1, asc2);
            listViewEmployees.Items.Clear();
            foreach (var emp in sorted)
            {
                var item = new ListViewItem(emp.FullName);
                item.SubItems.Add(emp.Age.ToString());
                item.SubItems.Add(emp.Salary.ToString("C"));
                item.SubItems.Add(emp.EmploymentType);
                listViewEmployees.Items.Add(item);
            }
        }
    }
}