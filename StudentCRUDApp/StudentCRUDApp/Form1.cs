using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Runtime.Remoting.Contexts;

namespace StudentCRUDApp
{
    public partial class Form1: Form
    {
        private string connectionString = "Server=DESKTOP-BFLOI79\\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;";
    
        public Form1()
        {
            InitializeComponent();
            load_data();
        }

        private void load_data() {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                connect.Open();

                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Students", connect);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                studentData.DataSource = dt;
            }
        }

        private void add_Click(object sender, EventArgs e)
        {
            string fname = tb_fname.Text;
            string lname = tb_lname.Text;
            string age = tb_age.Text;
            string course = tb_course.Text;

            if (fname == "" || lname == "" || age == "" || course == "")
            {
                MessageBox.Show("Please input data");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                connect.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO Students(Firstname, LastName, Age, Course) VALUES(@FirstName, @LastName, @Age, @Course)", connect);
                cmd.Parameters.AddWithValue("@FirstName", fname);
                cmd.Parameters.AddWithValue("@LastName", lname);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Course", course);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student Added");
            }
            load_data();
            clear_tb();
        }

        private void edit_Click(object sender, EventArgs e)
        {
            string fname = tb_fname.Text;
            string lname = tb_lname.Text;
            string age = tb_age.Text;
            string course = tb_course.Text;
            string studentID = tb_id.Text;

            if (fname == "" || lname == "" || age == "" || course == "" || studentID == "")
            {
                MessageBox.Show("Please input data");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString)) {
                connect.Open();

                string query = "UPDATE Students SET Firstname = @FirstName, LastName = @Lastname, Age = @Age, Course = @Course WHERE StudentID = @StudentID";
                SqlCommand cmd = new SqlCommand(query, connect);

                cmd.Parameters.AddWithValue("@FirstName", fname);
                cmd.Parameters.AddWithValue("@LastName", lname);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@StudentID", studentID);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student information updated");
            }
            load_data();
            clear_tb();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            string studentID = tb_id.Text;

            if (studentID == "")
            {
                MessageBox.Show("Please input data");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                connect.Open();
                string query = "DELETE FROM Students WHERE StudentID = @StudentID";
                SqlCommand cmd = new SqlCommand(query, connect);
                cmd.Parameters.AddWithValue("StudentID", studentID);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student deleted!");
            }
            load_data();
            clear_tb();
        }

        private void load_Click(object sender, EventArgs e)
        {
            string studentID = tb_id.Text;

            if (studentID == "")
            {
                MessageBox.Show("No student ID is added. Please input ID.");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                connect.Open();
                string query = "SELECT * FROM Students WHERE StudentID = @StudentID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connect);
                adapter.SelectCommand.Parameters.AddWithValue("StudentID", studentID);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                studentData.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No student ID found!");
                    return;
                }

                tb_fname.Text = dt.Rows[0]["FirstName"].ToString();
                tb_lname.Text = dt.Rows[0]["LastName"].ToString();
                tb_age.Text = dt.Rows[0]["Age"].ToString();
                tb_course.Text = dt.Rows[0]["Course"].ToString();
            }
            
        }

        private void tb_id_TextChanged(object sender, EventArgs e)
        {

        }

        private void fname_Click(object sender, EventArgs e)
        {

        }

        private void refresh_Click(object sender, EventArgs e)
        {
            load_data();
            clear_tb();
        }

        private void clear_tb()
        {
            tb_id.Text = "";
            tb_fname.Text = "";
            tb_lname.Text = "";
            tb_age.Text = "";
            tb_course.Text = "";
        }
    }
}
