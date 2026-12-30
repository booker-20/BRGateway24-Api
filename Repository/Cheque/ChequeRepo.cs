using BRGateway24.Helpers;
using BRGateway24.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using SwiftApi.Repository.Security;
using System.Data;
using BRGateway24.DataAccess;

namespace BRGateway24.Repository.Cheque
{

    public class ChequeRepo : IChequeRepo
    {
        private readonly AppSettings _appSettings;
        public string _connString = string.Empty;
        private readonly ISystemSecurity _systemSecurity;
    

    public ChequeRepo(AppSettings appSettings, ISystemSecurity systemSecurity)
    {
        _appSettings = appSettings;
        _systemSecurity = systemSecurity;
    }

        public async Task<MainResponse> RequestChequeBookAsync(ChequeBookRequest ChequeBookRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strJsonData = JsonConvert.SerializeObject(ChequeBookRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.REQUESTCHEQUEBOOK, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strJsonData;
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

                            if (res.Status == "000" || res.Status == "999")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = "",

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
        public async Task<MainResponse> RequestgetBranchAsync(GetBranch getBranch)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strJsonData = JsonConvert.SerializeObject(getBranch);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETBRANCH, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strJsonData;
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

                            if (res.Status == "000" || res.Status == "999")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = "",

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


        public async Task<MainResponse> StopChequePaymentAsync(StopChequePayment StopChequePayment)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strJsonData = JsonConvert.SerializeObject(StopChequePayment);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.STOPCHEQUEPAYMENT, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strJsonData;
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

                            if (res.Status == "000" || res.Status == "999")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = "",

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

        public async Task<MainResponse> NotifyLostChequeAsync(NotifyLostCheque NotifyLostCheque)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strJsonData = JsonConvert.SerializeObject(NotifyLostCheque);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.NOTIFYLOSTCHEQUE, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strJsonData;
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

                            if (res.Status == "000" || res.Status == "999")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = "",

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


        public async Task<MainResponse> GetChequeStatusAsync(GetChequeStatus GetChequeStatus)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strJsonData = JsonConvert.SerializeObject(GetChequeStatus);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETCHEQUESTATUS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strJsonData;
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

                            if (res.Status == "000" || res.Status == "999")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainResponse = reader.ConvertToObject<MainResponse>();
                                }

                            }
                            mainResponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = "",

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