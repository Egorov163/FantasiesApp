using BL.Data.DbModels;

namespace BL.Contexts
{
    public class UserContext
    {
        public UserDbModel? CurrentUser { get; set; }
    }
}
