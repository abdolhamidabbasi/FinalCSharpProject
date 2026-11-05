using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalCSharpProject.WinFormsApp.Forms
{
    public partial class LayoutForm : Form
    {
        public LayoutForm()
        {
            InitializeComponent();
        }

        private void دانشجویانToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ثبتنامدانشجوToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegisterUserForm registerUserForm = new RegisterUserForm();
            registerUserForm.Show();
        }

        private void لیستدانشجویانToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserListForm userListForm = new UserListForm();
            userListForm.Show();
        }

        private void ثبتترمToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddTermForm addTermForm = new AddTermForm();
            addTermForm.Show();
        }

        private void لیستترمToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TermListForm termListForm = new TermListForm();
            termListForm.Show();
        }
    }
}

