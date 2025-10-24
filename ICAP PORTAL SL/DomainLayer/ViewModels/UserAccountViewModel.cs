using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class UserAccountViewModel
    {
        public UserAccount User { get; set; }
        public class UserAccount
        {
            public int Id { get; set; }
            public string SlpCode { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string iCAPuser { get; set; }
            public string isActive { get; set; }
            public string UserType { get; set; }
        }
    }
}
