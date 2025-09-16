using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_4._2._2__new_
{

    public partial class FormStudents : Form
    {
        private readonly BindingList<Student> _students = new BindingList<Student>();
        public FormStudents()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FormStudents_Load(object sender, EventArgs e)
        {
            dgvStudents.AutoGenerateColumns = true;
            dgvStudents.DataSource = _students;

            //seed
            _students.Add(new Student { StudentId = "D001", Name = "Dan Chung", GPA = 3.82 });
            _students.Add(new Student { StudentId = "E002", Name = "DC", GPA = 3.45 });
            _students.Add(new Student { StudentId = "G003", Name = "eh", GPA = 3.91 });

            //default? 
            nudGPA.Value = 3.50M;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var id = txtStudentId.Text.Trim();
            var name = txtStudentName.Text.Trim();
            var gpa = (double)nudGPA.Value;


            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Student ID required");
                txtStudentId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Student Name Required");
                txtStudentName.Focus(); return;
            }
            if (gpa < 0 || gpa > 4.0)
            {
                MessageBox.Show("GPA must be between 0.00 and 4.00.");
                nudGPA.Focus();
                return;
            }

            _students.Add(new Student
            {
                StudentId = id,
                Name = name,
                GPA = gpa
            });

        }

        private void btnSaveTop_Click(object sender, EventArgs e)
        {
            SaveStudenttoFile();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clearinputs();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var login = new FormLogin();
            login.Show();
            this.Close();
        }

        private void Clearinputs()
        {
            txtStudentId.Clear();
            txtStudentName.Clear();
            nudGPA.Value = 3.50M;
            txtStudentId.Focus();
        }

        private void SaveStudenttoFile()
        {
            if (_students.Count == 0)
            {
                MessageBox.Show("No Student to save");
                return;
            }

            var top = _students.OrderByDescending(s => s.GPA).First();

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filePath = Path.Combine(docPath, "Top Student.txt");

            string[] lines =
            {
                $"Saved: {DateTime.Now:G}",
                $"Student ID: {top.StudentId}",
                $"Student Name: {top.Name}",
                $"GPA: {top.GPA:F2}"
            };

            try
            {
                File.WriteAllLines(filePath, lines);
                MessageBox.Show($"Top student saved to:\n {filePath}, Saved");

            }
            catch
            {
                MessageBox.Show($"Could not save file");
            }
            
        }
    }
}
