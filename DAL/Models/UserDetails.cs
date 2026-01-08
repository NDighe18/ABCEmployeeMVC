using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class UserDetails
    {
        [Key]

        public int Id { get; set; }


        public string FirstName { get; set; }


        public string LastName { get; set; }


        public string EmailId { get; set; }


        public string Password { get; set; }


        public bool IsActive { get; set; } = true;
    }
}
