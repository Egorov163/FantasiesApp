using BL.Contexts;
using BL.Data;
using BL.Data.Repositories;
using BL.Service;
using ConsoleApp.Controls;

namespace ConsoleApp
{
    internal class App
    {
        // Контексты
        private readonly AppDbContext _appDbContext;
        private readonly UserContext _userContext;

        // Репозитории.
        private readonly UsersRepository _usersRepository;

        // Сервисы.
        private readonly UserService _userService;

        // Модули.
        private readonly UserModul _userModul;

        public App()
        {
            // Контексты
            _appDbContext = new AppDbContext();
            _userContext = new UserContext();

            // Репозитории.
            _usersRepository = new UsersRepository(_appDbContext);

            // Сервисы.
            _userService = new UserService(_usersRepository);

            // Модули.
            _userModul = new UserModul(_userService);
        }

        public void Start()
        {
            Console.WriteLine("Приветствую!");

            while (true)
            {
                Console.WriteLine("\nВыберите модуль");

                Console.WriteLine($"1 - {_userModul.ToString()}");
                Console.WriteLine($"2 - Выход");

                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    switch (result)
                    {
                        case 1:
                            _userModul.Start();
                            break;

                        case 2:
                            Environment.Exit(0);
                            break;

                        default:
                            Console.WriteLine("Ничего не понял, попробуй ещё раз");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Введи корректный ответ");
                }
            }
        }
    }
}
