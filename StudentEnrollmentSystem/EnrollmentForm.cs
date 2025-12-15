using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace StudentEnrollmentSystem
{
    public partial class EnrollmentForm : Form
    {

        public EnrollmentForm(Form1 callingForm)
        {
            InitializeComponent();
            LoadStudents();
            LoadSemesters();
            LoadSchoolYears();
            LoadSubjects();
        }

        private void LoadStudents()
        {
            using (var conn = DB.GetConnection())
            {
                conn.Open();
                string query = "SELECT student_id, CONCAT(first_name, ' ', last_name) AS name FROM students";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbStudent.DataSource = dt;
                cmbStudent.DisplayMember = "name";
                cmbStudent.ValueMember = "student_id";
            }
        }

        private void LoadSemesters()
        {
            cmbSemester.Items.Add("1st Semester");
            cmbSemester.Items.Add("2nd Semester");
            cmbSemester.SelectedIndex = 0;
        }

        private void LoadSchoolYears()
        {
            cmbSchoolYear.Items.Add("2025-2026");
            cmbSchoolYear.Items.Add("2026-2027");
            cmbSchoolYear.SelectedIndex = 0;
        }

        private List<string> validSubjects = new List<string> { "CC104", "PF101", "PATHFIT", "OOP", "CFE" };

        private void LoadSubjects()
        {
            cmbSubjects.Items.Clear();
            foreach (var subj in validSubjects)
            cmbSubjects.Items.Add(subj);

            cmbSubjects.SelectedIndex = -1;
        }

        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            if (cmbSubjects.SelectedItem == null)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }

            string subject = cmbSubjects.SelectedItem.ToString();

            if (lbEnrolledSubjects.Items.Contains(subject))
            {
                MessageBox.Show("This subject is already added.");
                return;
            }
            lbEnrolledSubjects.Items.Add(subject);
        }

        private void btnRemoveSubject_Click(object sender, EventArgs e)
        {
            int index = lbEnrolledSubjects.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Please select a subject to remove.");
                return;
            }

            lbEnrolledSubjects.Items.RemoveAt(index);
        }

        private void btnSaveEnrollment_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedIndex == -1)
            {
                MessageBox.Show("Select a student.");
                return;
            }

            if (lbEnrolledSubjects.Items.Count == 0)
            {
                MessageBox.Show("No subjects selected.");
                return;
            }

            int studentId = Convert.ToInt32(cmbStudent.SelectedValue);
            string studentName = cmbStudent.Text;
            string semester = cmbSemester.SelectedItem.ToString();
            string schoolYear = cmbSchoolYear.SelectedItem.ToString();

            string connectionString = "server=localhost;database=student_system;uid=root;pwd=kenneth;";

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT id FROM enrolled_subjects WHERE name = @name";
                int enrolledId = -1;
                using (var cmdCheck = new MySqlCommand(checkQuery, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@name", studentName);
                    var result = cmdCheck.ExecuteScalar();
                    if (result != null)
                        enrolledId = Convert.ToInt32(result);
                }

                if (enrolledId == -1)
                {
                    string insertQuery = "INSERT INTO enrolled_subjects (name) VALUES (@name)";
                    using (var cmdInsert = new MySqlCommand(insertQuery, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@name", studentName);
                        cmdInsert.ExecuteNonQuery();
                        enrolledId = Convert.ToInt32(new MySqlCommand("SELECT LAST_INSERT_ID()", conn).ExecuteScalar());
                    }
                }

                foreach (var item in lbEnrolledSubjects.Items)
                {
                    string subject = item.ToString();
                    string updateQuery = $"UPDATE enrolled_subjects SET `{subject}` = 'enrolled' WHERE id = @id";
                    using (var cmdUpdate = new MySqlCommand(updateQuery, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@id", enrolledId);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }

                string enrollmentQuery = @"INSERT INTO enrollments 
                                   (student_id, student_name, semester, school_year) 
                                   VALUES (@sid, @sname, @sem, @sy)";
                using (var cmdEnroll = new MySqlCommand(enrollmentQuery, conn))
                {
                    cmdEnroll.Parameters.AddWithValue("@sid", studentId);
                    cmdEnroll.Parameters.AddWithValue("@sname", studentName);
                    cmdEnroll.Parameters.AddWithValue("@sem", semester);
                    cmdEnroll.Parameters.AddWithValue("@sy", schoolYear);
                    cmdEnroll.ExecuteNonQuery();
                }
            }

            MessageBox.Show($"Enrollment saved for {studentName}!");
            lbEnrolledSubjects.Items.Clear();
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public class SubjectItem
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public override string ToString()
            {
                return Name;
            }
        }
    }
}




    

