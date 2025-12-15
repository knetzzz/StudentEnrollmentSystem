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
    public partial class AddStudentForm : Form
    {
        public int StudentID = 0;
        public AddStudentForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fname = txtFirstName.Text;
            string lname = txtLastName.Text;
            int age = int.Parse(txtAge.Text);
            string gender = rbMale.Checked ? "Male" : "Female";
            string course = cmbCourse.SelectedItem.ToString();

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd;
                if (StudentID == 0)
                {
                    string query = "INSERT INTO students (first_name, last_name, age, gender, course) " +
                                   "VALUES (@fname, @lname, @age, @gender, @course)";
                    cmd = new MySqlCommand(query, conn);
                }
                else
                {
                    string query = "UPDATE students SET first_name=@fname, last_name=@lname, age=@age, " +
                                   "gender=@gender, course=@course WHERE student_id=@id";
                    cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", StudentID);
                }

                cmd.Parameters.AddWithValue("@fname", fname);
                cmd.Parameters.AddWithValue("@lname", lname);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@course", course);

                cmd.ExecuteNonQuery();
                MessageBox.Show(StudentID == 0 ? "Student Added!" : "Student Updated!");
                this.Close();
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
