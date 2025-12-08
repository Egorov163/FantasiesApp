using BL.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp.UserModul
{
    public partial class RegUserForm : Form
    {
        // Сервисы
        private readonly UserService _userService;

        public RegUserForm(UserService userService)
        {
            _userService = userService;
            InitializeComponent();
        }

        private void RegUserButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(RegNameTextBox.Text) && !string.IsNullOrWhiteSpace(RegPasswordTextBox.Text))
            {
                if (!_userService.CheckUserByName(RegNameTextBox.Text))
                {
                    _userService.AddUser(RegNameTextBox.Text, RegPasswordTextBox.Text);
                    Close();
                }
                else
                {
                    MessageBox.Show("Пользователь с таким именем уже существует",
                        "",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Не заполнил имя или пароль",
                    "",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
