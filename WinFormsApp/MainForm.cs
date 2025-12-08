using BL.Contexts;
using BL.Data;
using BL.Data.Repositories;
using BL.Service;
using System;
using WinFormsApp.UserModul;

namespace WinFormsApp
{
    public partial class MainForm : Form
    {
        // Контексты
        private readonly AppDbContext _appDbContext;
        private readonly UserContext _userContext;

        // Репозитории.
        private readonly UsersRepository _usersRepository;

        // Сервисы.
        private readonly UserService _userService;
        public MainForm()
        {
            // Контексты
            _appDbContext = new AppDbContext();
            _userContext = new UserContext();

            // Репозитории.
            _usersRepository = new UsersRepository(_appDbContext);

            // Сервисы.
            _userService = new UserService(_usersRepository);

            InitializeComponent();
        }

        private void AddUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new RegUserForm(_userService);
            form.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void RemoveUserToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ModulsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ReadUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new UsersForm(_userService);
            form.Show();
        }
    }
}
