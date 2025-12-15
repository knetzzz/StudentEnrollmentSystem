using MySql.Data.MySqlClient;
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
    public partial class StudentRecords : Form
    {
        public StudentRecords()
        {
            InitializeComponent();

        }

        private void LoadStudents()
        {
            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM students";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvStudents.DataSource = dt;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            StudentRecords student = new StudentRecords();
            LoadStudents();
        }
            
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                AddStudentForm student = new AddStudentForm();
                student.StudentID = Convert.ToInt32(dgvStudents.CurrentRow.Cells["student_id"].Value);
                student.txtFirstName.Text = dgvStudents.CurrentRow.Cells["first_name"].Value.ToString();
                student.txtLastName.Text = dgvStudents.CurrentRow.Cells["last_name"].Value.ToString();
                student.txtAge.Text = dgvStudents.CurrentRow.Cells["age"].Value.ToString();
                if (dgvStudents.CurrentRow.Cells["gender"].Value.ToString() == "Male")
                    student.rbMale.Checked = true;
                else
                    student.rbFemale.Checked = true;
                student.cmbCourse.SelectedItem = dgvStudents.CurrentRow.Cells["course"].Value.ToString();
                student.ShowDialog();
                LoadStudents();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvStudents.CurrentRow.Cells["student_id"].Value);
                if (MessageBox.Show("Are you sure to delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (MySqlConnection conn = DB.GetConnection())
                    {
                        conn.Open();
                        string query = "DELETE FROM students WHERE student_id=@id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        LoadStudents();
                    }
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}