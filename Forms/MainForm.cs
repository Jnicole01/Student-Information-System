using StudebtInformationSystem.Models;
using StudebtInformationSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudebtInformationSystem.Forms
{
    public partial class MainForm : Form
    {
        static int StudentId = 0;
        public MainForm()
        {
            InitializeComponent();
            LoadSexItems();
        }

        /// <summary>
        /// Load sex items into the combo box control.
        /// Authoe: Jannah Balhag
        /// Date: Sept. 13, 2025
        /// </summary>
        private void LoadSexItems()
        {
            cmbSex.Items.Clear();
            cmbSex.DataSource = new BindingSource(StudentService.GetSexItems(), null);
            cmbSex.ValueMember = "Key";
            cmbSex.DisplayMember = "Value";
        }

        /// <summary>
        /// Load sex items into the specified combo box control.
        /// Author: Jannah Balhag
        /// Date: Sept. 13, 2025
        /// </summary>
        /// <param name="cmb"></param>
        private void LoadSexItems(ref ComboBox cmb)
        {
            cmb.Items.Clear();
            cmb.DataSource = new BindingSource(StudentService.GetSexItems(), null);
            cmb.ValueMember = "Value";
            cmb.DisplayMember = "Key";
        }
        /// <summary>
        /// Loads the list of students into the student list view control.
        /// Author: Deo Toh
        /// Date: Sept. 13, 2025
        /// </summary>
        /// <remarks>This method retrieves the list of students from the <see
        /// cref="StudentService.StudentList"/>  and populates the list view with their details, including ID, student
        /// number, and last name.  The list view is cleared before loading the new data.</remarks>
        private void LoadStudentList()
        {
            ListViewItem item;
            lvwStudents.Items.Clear();

            var list = StudentService.StudentList;
            foreach (var student in list)
            {
                item = lvwStudents.Items.Add(student.Id.ToString());
                item.SubItems.Add(student.StudentNo);
                item.SubItems.Add(student.CompleteName);
            }

        }

        /// <summary>
        /// This method adds a new student to the student list after validating the input fields.
        /// Author: Deo Toh
        /// Date: Sept. 13, 2025
        /// </summary>
        /// <exception cref="Exception"></exception>
        private void AddStudent()
        {
            if(String.IsNullOrWhiteSpace(txtStudentNo.Text))
                throw new Exception("Student is required.");

            if(String.IsNullOrWhiteSpace(txtLastName.Text))
                throw new Exception("Last Name is required.");
            
            if(String.IsNullOrWhiteSpace(txtFirstName.Text))
                throw new Exception("First Name is required.");

            if (cmbSex.SelectedIndex == 0)
                throw new Exception("Sex is required");

            StudentId++;
            StudentService studentService = new StudentService();
            StudentModel student = new StudentModel()
            {
                Id = StudentId,
                StudentNo = txtStudentNo.Text,
                LastName = txtLastName.Text,
                FirstName = txtFirstName.Text,
                MiddleName = txtMiddleName.Text,
                Sex = cmbSex.Text,
                BirthDate = dtpBirthDate.Value,
                ContactNo = txtContactNo.Text,
                EmailAddress = txtEmailAddress.Text
            };
            studentService.AddStudent(student);
            LoadStudentList();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                AddStudent();
                ResetInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occured: {ex.Message}", "System Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Resets all input fields to their default values.
        /// Author: Jannah Balhag
        /// Date: Sept. 13, 2025
        /// </summary>
        private void ResetInputFields()
        {
            //txtStudentNo.Clear();
            //txtLastName.Clear();
            //txtFirstName.Clear();
            //txtMiddleName.Clear();
            //cmbSex.SelectedIndex = 0;
            //dtpBirthDate.Value = DateTime.Now;
            //txtContactNo.Clear();
            //txtEmailAddress.Clear();


            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                {
                    ctrl.Text = string.Empty;
                }
                else if (ctrl is ComboBox)
                {
                    ((ComboBox)ctrl).SelectedIndex = 0;
                }
                else if (ctrl is DateTimePicker)
                {
                    ((DateTimePicker)ctrl).Value = DateTime.Now;
                }
            }

            txtStudentNo.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ResetInputFields();
        }

        /// <summary>
        /// Gets the selected student's information from the list view and displays it in a message box.
        /// Author: Deo Toh
        /// Date: Sept. 13, 2025
        /// </summary>
        private void GetStudentInfo()
        {
            var studentInfo = StudentService.StudentList.FirstOrDefault(s => s.Id.ToString() == lvwStudents.SelectedItems[0].Text);

            MessageBox.Show($"Student No.: {studentInfo.StudentNo}\nName: {studentInfo.CompleteName}\nSex: {studentInfo.Sex}");
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            GetStudentInfo();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            GetStudentInfo();
        }
    }
}
