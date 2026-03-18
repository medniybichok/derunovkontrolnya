using derunov.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace derunov
{
    public partial class AuthoForm : Form
    {
        public AuthoForm()
        {
            InitializeComponent();
        }

        private void AuthoForm_Load(object sender, EventArgs e)
        {
            Login.Text = "manager/admin";
            Password.Text = "123";
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            string login = Login.Text;
            string password = Password.Text;
            MessageBox.Show($"Вы ввели: {login} / {password}");
            if (login == "admin" && password == "123")
            {
                User.Id = 1;
                User.FirstName = "Григорий";
                User.SecondName = "Рябинин";
                User.MiddleName = "Андреевич";
                User.Role = "Администратор";

                MenuForm menu = new MenuForm();
                menu.Show();
                this.Hide();
            }
            else if (login == "manager" && password == "123")
            {
                User.Id = 2;
                User.FirstName = "Нелюбова";
                User.SecondName = "Дарья";
                User.MiddleName = "Николаевна";
                User.Role = "Менеджер А";

                MenuForm menu = new MenuForm();
                menu.Show();
                this.Hide();
            }
            else if (login == "accountant" && password == "123")
            {
                MessageBox.Show("Ваш аккаунт заблокирован !");
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }

        }
    }
}
