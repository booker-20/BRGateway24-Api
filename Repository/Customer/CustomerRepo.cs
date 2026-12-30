using BRGateway24.Helpers;
using Microsoft.Data.SqlClient;
using SwiftApi.Repository.Security;
using System.Data;

namespace BRGateway24.Repository.Customers
{
    public class CustomerRepo : ICustomerRepo
    {
        private readonly AppSettings _appSettings;
        public string _connString = string.Empty;
        private readonly ISystemSecurity _systemSecurity;
        


        public CustomerRepo(AppSettings appSettings,ISystemSecurity systemSecurity)
        {
            _appSettings = appSettings;
            _systemSecurity = systemSecurity;
        }

    }
}
