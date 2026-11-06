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
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Configs", "logins.txt");
            string[] logins = null;
            if (File.Exists(filePath))
            {
                logins = File.ReadAllLines(filePath);
            }
            else
            {
                MessageBox.Show("سیستم با مشکل مواجه شده");
            }
            if (logins == null || logins.Length == 0)
            {
                MessageBox.Show("سیستم با مشکل مواجه شده");
            }
            string username = userNameTextBox.Text;
            string password = passwordTextBox.Text;
            bool correctness = false;
            for (int i=0;i<logins.Length;i++)
            {
                var loginRow = logins[i];
                string[] login = loginRow.Split(',');
                if (username.ToLower().Trim() == login[0] && password == login[1])
                {
                    LayoutForm layoutForm = new LayoutForm();
                    layoutForm.Show();
                    correctness=true;
                    break;
                }
            }
            if(!correctness)
            {
                MessageBox.Show("نام کاربری یا کلمه عبور صحیح نیست.");
                userNameTextBox.Clear();
                passwordTextBox.Clear();
            }
        }
    }
}
