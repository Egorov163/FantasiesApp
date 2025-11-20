using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Data.DbModels
{
    public class UserDbModel : BaseDbModel
    {
        public required string Name { get; set; }
        public required string Password { get; set; }
    }
}
