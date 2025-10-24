using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public interface IUserManagementRepository
    {
        UserManagementViewModel GetUserAccounts();
        UserManagementViewModel GetUserAccountDetails(int userID);
        string UpdateUserAccount(UserManagementViewModel.UserAccount model);
        string AddUserAccount(UserManagementViewModel.UserAccount model);
        //bool CreateUser(UserManagementViewModel.UserAccount model, string id);

    }
}
