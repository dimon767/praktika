using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = inputUsername.Text.Trim();
            string password = inputPassword.Text;

            bool isAdmin = string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase)
                           && password == "admin";

            bool isManager = string.Equals(username, "manager", StringComparison.OrdinalIgnoreCase)
                              && string.IsNullOrEmpty(password);

            if (isAdmin)
            {
                using (var admin = new AdminForm("Управление БД - Администратор системы (Admin)", "Admin"))
                {
                    this.Hide();
                    admin.FormClosed += (s, args) => this.Show();
                    admin.ShowDialog(this);
                }
            }
            else if (isManager)
            {
                MessageBox.Show(
                    "Добро пожаловать, Иванов Иван Иванович!\nРоль: Manager",
                    "Успешный вход",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                using (var admin = new AdminForm("Управление БД - Иванов Иван Иванович (Manager)", "Manager"))
                {
                    this.Hide();
                    admin.FormClosed += (s, args) => this.Show();
                    admin.ShowDialog(this);
                }
            }
            else
            {
                MessageBox.Show(
                    "Неверное имя пользователя или пароль",
                    "Ошибка входа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                inputPassword.Clear();
                inputPassword.Focus();
            }
        }
    }
}
