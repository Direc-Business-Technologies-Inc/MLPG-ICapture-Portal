using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public interface IConfigurationRepository
    {
        string SaveSettings(ConfigurationViewModel.ConnectionSetting model);
        ConfigurationViewModel GetSetting();
    }
}
