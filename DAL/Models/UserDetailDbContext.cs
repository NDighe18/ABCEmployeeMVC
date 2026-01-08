using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class UserDetailDbContext : DbContext
    {
        public UserDetailDbContext(DbContextOptions<UserDetailDbContext> options) : base(options) { }
        public DbSet<UserDetails> UserDetails { get; set; }
    }
}
