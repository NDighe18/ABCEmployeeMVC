using DAL.Interface;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class Repositiry:IRepository
    {
        private readonly UserDetailDbContext db;

        public Repositiry(UserDetailDbContext db)
        {
            this.db = db;
        }


        public async Task<bool> AddUser(UserDetails user)
        {
            if (user == null)
            {
                return false;
            }
            await db.UserDetails.AddAsync(user);
            db.SaveChanges();
            return true;
        }

        public async Task<bool> EditUser(UserDetails user)
        {
            if (user == null)
            {
                return false;
            }
            db.UserDetails.Update(user);
            db.SaveChanges();
            return true;
        }

        public async Task<UserDetails> GetUser(int id)
        {
            var user = await db.UserDetails.FindAsync(id);
            return user;
        }

        public async Task<IList<UserDetails>> GetUsersList()
        {
            var userlist = await db.UserDetails.ToListAsync();
            return userlist;
        }
    }
}
