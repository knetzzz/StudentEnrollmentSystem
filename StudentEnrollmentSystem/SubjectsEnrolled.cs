using System;
using MySql.Data.MySqlClient;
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
    public partial class SubjectsEnrolled : Form
    {
        public int StudentId { get; set; }

        public SubjectsEnrolled()
        {
            InitializeComponent();
        }
        private void LoadStudents()
        {
            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM enrolled_subjects";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvSubjects.DataSource = dt;
            }
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            SubjectsEnrolled student = new SubjectsEnrolled();
            LoadStudents();
        }

        private void btnEditSubject_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow == null)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            EditEnrollmentForm edit = new EditEnrollmentForm();

            edit.StudentId = Convert.ToInt32(
                dgvSubjects.CurrentRow.Cells["id"].Value
            );

            edit.StudentName = dgvSubjects.CurrentRow.Cells["name"].Value.ToString();

            edit.ShowDialog();
            LoadStudents();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}
