using BRGateway24.DataAccess;
using BRGateway24.Helpers;
using BRGateway24.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using SwiftApi.Repository.Security;
using System.Data;

namespace BRGateway24.Repository.Deposits
{
    public class DepositsRepo:IDepositsRepo
    {
        private readonly AppSettings _appSettings;
        public string _connString = string.Empty;
        private readonly ISystemSecurity _systemSecurity;
        public DepositsRepo(AppSettings appSettings, ISystemSecurity systemSecurity)
        {
            _appSettings = appSettings;
            _systemSecurity = systemSecurity;
        }

        public async Task<MainResponse> AddFDAccountAsync(AddFDAccountRequest addFDAccountRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strAddFDAccountRequest = JsonConvert.SerializeObject(addFDAccountRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.FIXEDDEPOSIT, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strAddFDAccountRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        await sql.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                res = reader.ConvertToObject<Response>();
                            }
                            reader.NextResult();

                            if (res.Status == "00" || res.Status == "99")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = ""
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                return mainResponse;
            }
        }

        public async Task<MainResponse> GetFDAccountsAsync(GetFDAccountsRequest getFDAccountsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strGetFDAccountsRequest = JsonConvert.SerializeObject(getFDAccountsRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETFDACCOUNTS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strGetFDAccountsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        await sql.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                res = reader.ConvertToObject<Response>();
                            }
                            reader.NextResult();

                            if (res.Status == "00" || res.Status == "99")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = ""
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                return mainResponse;
            }
        }


        public async Task<MainResponse> StopFDAccountsAsync(StopFDAccountsRequest stopFDAccountsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strGetFDAccountsRequest = JsonConvert.SerializeObject(stopFDAccountsRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.STOPFDACCOUNTS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strGetFDAccountsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        await sql.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                res = reader.ConvertToObject<Response>();
                            }
                            reader.NextResult();

                            if (res.Status == "00" || res.Status == "99")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = ""
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                return mainResponse;
            }
        }


        public async Task<MainResponse> FDCalculatorAsync(FDCalculator fdCalculator)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strGetFDAccountsRequest = JsonConvert.SerializeObject(fdCalculator);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.FDCALCULATOR, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strGetFDAccountsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        await sql.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                res = reader.ConvertToObject<Response>();
                            }
                            reader.NextResult();

                            if (res.Status == "00" || res.Status == "99")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = ""
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                return mainResponse;
            }
        }


        public async Task<MainResponse> GoalBasedSavingAsync(GoalBasedSavingRequest goalBasedSavingRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strGetFDAccountsRequest = JsonConvert.SerializeObject(goalBasedSavingRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETGOALBASEDSAVING, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strGetFDAccountsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        await sql.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                res = reader.ConvertToObject<Response>();
                            }
                            reader.NextResult();

                            if (res.Status == "00" || res.Status == "99")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = ""
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                return mainResponse;
            }
        }


    }
}
