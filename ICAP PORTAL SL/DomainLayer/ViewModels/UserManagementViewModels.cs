using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DomainLayer.ViewModels
{
    public class UserManagementViewModel
    {
        public List<ViewUser> ViewUsers { get; set; }
        public UpdateUserViewModel updateUserViewModel { get; set; }

        public List<UserAccount> userAccounts { get; set; }
        public List<UserType> userTypes { get; set; }
        public class UserType
        {
            public string Code { get; set; }
            public string Name { get; set; }
        }
        public UserAccount userAccountDetails { get; set; }

        public class UserAccount
        {
            public string Id { get; set; }
            public string UserType { get; set; }
            public string Name { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string PosID { get; set; }
            public string UserID { get; set; }
            public string UserName { get; set; }
            public string Password { get; set; }
            public string JobTitle { get; set; }
            public string Position { get; set; }
            public string Mobile { get; set; }
            public string CreateDate { get; set; }
            public string isActive { get; set; }
            public string iCAP { get; set; }
        }
    }

    public class ViewUser
    {
        public string Id { get; set; }
        public string UserType { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CreateDate { get; set; }
        public string UserName { get; set; }

        public bool IsActive { get; set; }
    }


    public class UpdateUserViewModel
    {
        public string Id { get; set; }
        [EmailAddress]
        [Required]
        [Display(Name = "Email Address")]
        public string Email { get; set; }
        public bool IsActive { get; set; }
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        [Display(Name = "Middle Name")]
        public string MiddleName { get; set; }
    }
}
