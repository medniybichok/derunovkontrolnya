using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using derunov.model;

namespace derunov.model
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            label1.Text = $"Добро пожаловать, {User.GetFullName()}";
            label2.Text = $"Роль: {User.Role}";
            if (User.Role == "Менеджер А" || User.Role == "Менеджер С")
            {
                button1.Enabled = true;
            }
            else
            {
                button1.Enabled = false;
            }

            if (User.Role == "Администратор") 
            {
                button.Enabled = true;
            }
            else
            {
                button2.Enabled = false;
            }
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            AuthoForm autho = new AuthoForm();
            autho.Show();
            this.Close();
        }

        private void buttonMall_Click(object sender, EventArgs e)
        {
            MallsForm mform = new MallsForm();
            mform.Show();
            this.Hide();
        }

        private void buttonTen_Click(object sender, EventArgs e)
        {
            TenantsForm tform = new TenantsForm();
            tform.Show();
            this.Hide();
        }
    }
}
