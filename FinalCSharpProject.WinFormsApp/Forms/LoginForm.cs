using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalCSharpProject.WinFormsApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            if(userNameTextBox.Text== "hamid" && passwordTextBox.Text =="123")
            {
                LayoutForm layoutForm = new LayoutForm();
                layoutForm.Show();
            }
        }
    }
}
