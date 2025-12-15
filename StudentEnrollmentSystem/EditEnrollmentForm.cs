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
    public partial class EditEnrollmentForm : Form
    {
        public int StudentId { get; set; }

        public EditEnrollmentForm()
        {
            InitializeComponent();
        }
        public string StudentName
        {
            set { lblName.Text = value; }
        }
        private void EditEnrollmentForm_Load(object sender, EventArgs e)
        {
            cmbSubject.Items.AddRange(new string[]
        {
                "CC104",
                "PF101",
                "PATHFIT",
                "OOP",
                "CFE"
        });

            cmbStatus.Items.AddRange(new string[]
        {
                "enrolled",
                "not_enrolled"
        });
        }

        private void cmbSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                string query = $"SELECT {cmbSubject.Text} FROM enrolled_subjects WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", StudentId);

                cmbStatus.Text = cmd.ExecuteScalar().ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbSubject.SelectedIndex == -1 || cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select subject and status.");
                return;
            }

            string subject = cmbSubject.Text;
            string status = cmbStatus.Text;

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                string query = $@"UPDATE enrolled_subjects
                          SET {subject} = @status
                          WHERE id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", StudentId);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Enrollment updated successfully.");
            this.Close();
        }
    }
}



