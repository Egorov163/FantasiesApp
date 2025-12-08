using BL.Data.DbModels;
using BL.Data.Repositories;

namespace BL.Service
{
    public class UserService
    {
        private readonly UsersRepository _usersRepository;
        public UserService(UsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }

        /// <summary>
        /// Добавляет нового пользователя в репозиторий с указанными именем и паролем.
        /// </summary>
        /// <param name="name">Имя добавляемого пользователя.</param>
        /// <param name="password">Пароль нового пользователя.</param>
        public void AddUser(string name, string password)
        {
            var hashPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new UserDbModel()
            {
                Name = name,
                Password = hashPassword
            };

            _usersRepository.Add(newUser);
        }

        public void RemoveUser(int id)
        {
            _usersRepository.Remove(id);
        }

        public void RemoveUser(UserDbModel user)
        {
            _usersRepository.Remove(user);
        }

        /// <summary>
        /// Определяет, существует ли пользователь с указанным именем в репозитории..
        /// </summary>
        /// <param name="name">Имя пользователя, существование которого проверяется.</param>
        /// <returns>true, если пользователь с указанным именем существует; в противном случае false.</returns>
        public bool CheckUserByName(string name)
        {
            return _usersRepository.CheckUserByName(name);
        }

        /// <summary>
        /// Извлекает все записи о пользователях из БД.
        /// </summary>
        /// <returns>Список объектов.</returns>
        public List<UserDbModel> GetAllUser()
        {
            return _usersRepository.GetAll();
        }
    }
}
