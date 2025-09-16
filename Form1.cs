using System;
using System.Windows.Forms;



namespace Assignment_4._2._2__new_
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtUser.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = txtUser.Text.Trim();
            var pass = txtPass.Text;

            if (user == "Teacher" && pass == "Admin")
            {
                var studentsForm = new FormStudents();
                studentsForm.FormClosed += (s, args) => this.Close();

                studentsForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid User");

                txtPass.Clear();
                txtUser.Focus();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
