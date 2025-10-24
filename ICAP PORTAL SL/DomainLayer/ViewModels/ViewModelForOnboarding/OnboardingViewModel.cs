using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels.ViewModelForOnboarding
{
    public class OnboardingViewModel
    {
        public class UserViewModel
        {
            public int Id { get; set; }
            public int EmpId { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string iCAPuser { get; set; }
            public string isActive { get; set; }
            public bool ToSync { get; set; }
        }
    }
}
