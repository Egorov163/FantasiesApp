using BL.Data.DbModels;

namespace BL.Data.Repositories
{
    public class UsersRepository : BaseRepository<UserDbModel>
    {
        public UsersRepository(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public bool CheckUserByName(string name)
        {
            return _entities.Any(u => u.Name == name);
        }
    }
}
