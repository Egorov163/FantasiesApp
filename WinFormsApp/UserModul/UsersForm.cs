using BL.Service;

namespace WinFormsApp.UserModul
{
    public partial class UsersForm : Form
    {
        UserService _userService;

        public UsersForm(UserService userService)
        {
            _userService = userService;

            InitializeComponent();
            LoadUsersData();
        }

        private void LoadUsersData()
        {
            var users = _userService.GetAllUser();
            UsersDataGridView.DataSource = users;
        }

        private void AddUserButton_Click(object sender, EventArgs e)
        {
            var form = new RegUserForm(_userService);
            form.ShowDialog();
            LoadUsersData();
        }

        /// <summary>
        /// Удалить пользователя.
        /// </summary>
        private void RemoveUserButton_Click(object sender, EventArgs e)
        {
            var userId = UsersDataGridView.SelectedRows[0].Cells[2].Value;

            if (userId is int)
            {
                _userService.RemoveUser((int)userId);
                MessageBox.Show($"Пользователь с id {userId} удалён", "Успех",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadUsersData();
            }
        }

        private void UpdateUserButton_Click(object sender, EventArgs e)
        {

        }

        private void ReadUsersForm_Load(object sender, EventArgs e)
        {

        }

        private void ReadUsersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
