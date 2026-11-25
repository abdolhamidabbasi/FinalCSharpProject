using FinalCSharpProject.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using FinalCSharpProject.BusinessLayer.Businesses;
using FinalCSharpProject.BusinessLayer.Dtos;
//using static System.Net.WebRequestMethods;

namespace FinalCSharpProject.WinFormsApp.Forms
{
    public partial class RegisterUserForm : Form
    {
        StudentBusiness studentBusiness = new();
        public RegisterUserForm()
        {
            InitializeComponent();

            //Show Data

            StudentBusiness studentBusiness = new StudentBusiness();
            userDataGridView.DataSource = studentBusiness.GetStudents();
        }

        private void userCreationBtn_Click(object sender, EventArgs e)
        {
            RegisterStudentByAdminDto dto = new RegisterStudentByAdminDto()
            {
                firstName = firstNameTextBox.Text,
                lastName = lastNameTextBox.Text,
                mobileNumber = mobileNumberTextBox.Text,
                nationalCode = nationalCodeTextBox.Text,
                birthDate = birthDateTimePicker.Value,
            };
            StudentBusiness studentBusiness = new StudentBusiness();
            studentBusiness.RegisterByAdmin(dto);
            userDataGridView.DataSource = studentBusiness.GetStudents();
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            mobileNumberTextBox.Clear();
            nationalCodeTextBox.Clear();

            //firstNameTextBox.Text = default;
            //lastNameTextBox.Text = default;
            //mobileNumberTextBox.Text = default;
            //nationalCodeTextBox.Text = default;
        }

        private void mockDataBtn_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "MockData", "students.json");
            string json = null;
            if (File.Exists(filePath))
            {
                json = File.ReadAllText(filePath);
            }
            else
            {
                MessageBox.Show("cant find the file.");

            }
            List<Student> students = JsonConvert.DeserializeObject<List<Student>>(json);
            userDataGridView.DataSource = students;
        }

    }
}
