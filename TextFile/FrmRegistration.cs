using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextFile
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentNo.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtMiddleName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                string.IsNullOrWhiteSpace(txtContactNo.Text) ||
                cbGender.SelectedIndex == -1 ||
                cbProgram.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields!", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] studentInfo = {
            "Student No.: " + txtStudentNo.Text,
            "Full Name: " + txtLastName.Text + ", " + txtFirstName.Text + " " + txtMiddleName.Text,
            "Age: " + txtAge.Text,
            "Birthday: " + dtpBirthday.Value.ToShortDateString(),
            "Gender: " + cbGender.SelectedItem.ToString(),
            "Program: " + cbProgram.SelectedItem.ToString(),
            "Contact No.: " + txtContactNo.Text
        };

            string fileName = txtStudentNo.Text + ".txt";
            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, fileName)))
            {
                foreach (string info in studentInfo)
                {
                    outputFile.WriteLine(info);
                    Console.WriteLine(info);
                }
            }

            MessageBox.Show("Registration file created successfully!\nLocation: " +
                           Path.Combine(docPath, fileName),
                           "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearForm();
        }

        private void ClearForm()
        {
            txtStudentNo.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            cbGender.SelectedIndex = -1;
            cbProgram.SelectedIndex = -1;
            dtpBirthday.Value = DateTime.Now;
            txtContactNo.Clear();
        }

        private void FrmRegistration_Load(object sender, EventArgs e)
        {

            cbGender.Items.Add("Male");
            cbGender.Items.Add("Female");

            cbProgram.Items.Add("Bachelor of Science in Information Technology");
            cbProgram.Items.Add("Bachelor of Science in Computer Science");
            cbProgram.Items.Add("Bachelor of Science in Information Systems");
        }
    }
}
