using BL.Service;

namespace ConsoleApp.Controls
{
    internal class UserModul
    {
        private readonly UserService _userService;

        public UserModul(UserService userService)
        {
            _userService = userService;
        }

        public void Start()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine($"\nМодуль: {ToString()}");
                Console.WriteLine("1 - создать пользователя");
                Console.WriteLine("2 - удалить пользователя");
                Console.WriteLine("3 - вывести всех пользователей");
                Console.WriteLine("4 - выход");

                var request = Console.ReadLine();

                if (int.TryParse(request, out int result))
                {
                    switch (result)
                    {
                        case 1:
                            CreateUser();
                            break;

                        case 2:
                            RemoveUser();
                            break;

                        case 3:
                            ReadUsers();
                            break;

                        case 4:
                            exit = true;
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

        /// <summary>
        /// Создаёт нового пользователя, запрашивая имя пользователя и пароль через консоль.
        /// </summary>
        private void CreateUser()
        {
            Console.WriteLine("Введите имя пользователя: ");
            var name = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(name))
            {
                if (!_userService.CheckUserByName(name))
                {
                    Console.WriteLine("Введите пароль: ");
                    var password = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        _userService.AddUser(name, password);
                    }
                    else
                    {
                        Console.WriteLine("Вы не ввели пароль.");
                    }

                }
                else
                {
                    Console.WriteLine($"Пользователь с именем {name} уже существует");
                }
            }
            else
            {
                Console.WriteLine("Вы не ввели имя пользователя.");
            }
        }

        /// <summary>
        /// Предлагает пользователю ввести идентификатор пользователя и удаляет соответствующего пользователя из системы.
        /// </summary>
        private void RemoveUser()
        {
            Console.WriteLine("Введите id пользователя: ");
            var id = Console.ReadLine();

            if (int.TryParse(id, out int result))
            {
                _userService.RemoveUser(result);
            }
            else
            {
                Console.WriteLine("Ничего не понял");
            }
        }

        /// <summary>
        /// Выводит список всех пользователей на консоль.
        /// <summary>
        private void ReadUsers()
        {
            var usersList = _userService.GetAllUser();

            if (usersList is not null)
            {
                foreach (var user in usersList)
                {
                    Console.WriteLine($"ID - {user.Id} Имя - {user.Name}");
                }
            }
            else
            {
                Console.WriteLine("Пользователи не добавлены.");
            }
        }

        public override string ToString()
        {
            return "Пользователи";
        }
    }
}
