using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interface
{
    public interface IRepository
    {
        public Task<bool> AddUser(UserDetails userDetail);
        public Task<bool> EditUser(UserDetails userDetail);
        public Task<UserDetails> GetUser(int id);
        public Task<IList<UserDetails>> GetUsersList();

    }
}
