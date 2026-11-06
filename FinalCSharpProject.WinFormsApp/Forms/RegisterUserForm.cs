using FinalCSharpProject.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalCSharpProject.WinFormsApp.Forms
{
    public partial class RegisterUserForm : Form
    {
        List<User> users = new List<User>();
        public RegisterUserForm()
        {
            InitializeComponent();
        }

        private void userCreationBtn_Click(object sender, EventArgs e)
        {
            string firstName = firstNameTextBox.Text;
            string lastName = lastNameTextBox.Text;
            string mobileNumber = mobileNumberTextBox.Text;
            string nationalCode = nationalCodeTextBox.Text;
            User user = new User(firstName, lastName, mobileNumber, nationalCode);
            users.Add(user);
            userDataGridView.DataSource = users;
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            mobileNumberTextBox.Clear();
            nationalCodeTextBox.Clear();

        }
    }
}
