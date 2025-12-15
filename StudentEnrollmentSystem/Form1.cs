using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentEnrollmentSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddStudentForm addForm = new AddStudentForm();
            addForm.ShowDialog();
            this.Show();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            this.Hide();
            EnrollmentForm enrollForm = new EnrollmentForm(this);
            enrollForm.ShowDialog();
            this.Show();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            this.Hide();
            StudentRecords recordsForm = new StudentRecords();
            recordsForm.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SubjectsEnrolled anotherForm = new SubjectsEnrolled();
            anotherForm.Show();
            this.Hide();
        }
    }
}
