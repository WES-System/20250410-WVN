using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XW.Framework.LoginSystem.Componet;

namespace XW.Framework.LoginSystem.Service
{
    /*
     *********************************************************************
     *版本:V1.0
     *作者:Xiwei
     *创建时间:2023/5/20 16:55:33
     *描述:
     **********************************************************************
    */
    public class UserService
    {
        public bool UserLogin(string username,string password)
        {
            try
            {
                Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                string _username = configuration.AppSettings.Settings["username"].Value;
                string _psd = configuration.AppSettings.Settings["password"].Value;
                if (username == _username && Utils.GetMD5Str(password) == _psd)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
        }

        public void UserRestPsd(string orgPsd)
        {
            Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            configuration.AppSettings.Settings["password"].Value = Utils.GetMD5Str(orgPsd); 
            configuration.Save(ConfigurationSaveMode.Modified);
        }
    }
}
