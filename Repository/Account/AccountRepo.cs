using Azure;
using Azure.Core;
using BRGateway24.DataAccess;
using BRGateway24.Helpers;
using BRGateway24.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SwiftApi.Repository.Security;
using System.Data;
using Response = BRGateway24.Models.Response;

namespace BRGateway24.Repository.AccountRepo
{
    public class AccountRepo : IAccountRepo
    {
        private readonly AppSettings _appSettings;
        public string _connString = string.Empty;
        private readonly ISystemSecurity _systemSecurity;



        public AccountRepo(AppSettings appSettings, ISystemSecurity systemSecurity)
        {
            _appSettings = appSettings;
            _systemSecurity = systemSecurity;
        }

        public async Task<ExternalMainResponse> GetAccountDetailsAsync(AccountDetailsModel accountdetailsmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountdetailsmodel);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.ACCOUNTDETAILS, sql))
                    {
                        SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;



                        //Response res = new Response();
                       // await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }
                           /* while (await reader.ReadAsync())
                            {
                                res = reader.ConvertToObject<Response>();
                            }
                            reader.NextResult();

                            if (res.Status == "000" || res.Status == "999")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainresponse = reader.ConvertToObject<ExternalMainResponse>();
                                }

                            }*/
                            /*
                            mainresponse = new ExternalMainResponse()
                            {
                                resp = res,
                               // OurBranchID = "",
                                //strCode = "",
                                //UniqueKey = ""
                            };*/

                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                return null;
            }
        
    }
        public async Task<ExternalMainResponse> GetAccountsList(AccountVerificationDetails accountdetailsmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountdetailsmodel);
                UserInfo userInfo = _appSettings.userInfo;
                //  _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (System.Data.SqlClient.SqlConnection sql = _systemSecurity.GetConnectionV2(_appSettings.DBType, _appSettings.DBConnectionPath))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.GetAccountsListQuantam, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        //  param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //  param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;



                        //Response res = new Response();
                        //await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                //Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }


                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                mainresponse = new ExternalMainResponse() { Status = "999", Message = ex.Message };
                return mainresponse;
            }

        }
        
        public async Task<ExternalMainResponse> GetAccountTransactionHistory(AccountTransactionHistory accountdetailsmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountdetailsmodel);
                UserInfo userInfo = _appSettings.userInfo;
                //  _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (System.Data.SqlClient.SqlConnection sql = _systemSecurity.GetConnectionV2(_appSettings.DBType, _appSettings.DBConnectionPath))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.AccountTransactionHistory, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        //  param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //  param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;



                        //Response res = new Response();
                        //await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                //Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }


                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                mainresponse = new ExternalMainResponse() { Status = "999", Message = ex.Message };
                return mainresponse;
            }

        }

        public async Task<ExternalMainResponse> GetAccountVerificationDetailsAsync(AccountVerificationDetails accountdetailsmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountdetailsmodel);
                UserInfo userInfo = _appSettings.userInfo;
              //  _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (System.Data.SqlClient.SqlConnection sql = _systemSecurity.GetConnectionV2(_appSettings.DBType, _appSettings.DBConnectionPath))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.ACCOUNTVERIFICATIONDETAILS, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                      //  param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                      //  param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;



                        //Response res = new Response();
                        //await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                //Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }
                            

                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                mainresponse = new ExternalMainResponse() { Status = "999", Message = ex.Message };
                return mainresponse;
            }

        }

        

        public async Task<ExternalMainResponse> GetClientLoanHistory(AccountVerificationDetails accountbalmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountbalmodel);
                UserInfo userInfo = _appSettings.userInfo;
                // _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                // using ( SqlConnection sql = new SqlConnection(_connString))
                using (System.Data.SqlClient.SqlConnection sql = _systemSecurity.GetConnectionV2(_appSettings.DBType, _appSettings.DBConnectionPath))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.GetClientLoanHistory, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        //param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;
                        // Response res = new Response();
                        // await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                //Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }
                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                mainresponse = new ExternalMainResponse() { Status = "999", Message = ex.Message };
                return mainresponse;
            }
        }
        public async Task<ExternalMainResponse> GetKYCFromAccountAsync(AccountVerificationDetails accountbalmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountbalmodel);
                UserInfo userInfo = _appSettings.userInfo;
                // _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                // using ( SqlConnection sql = new SqlConnection(_connString))
                using (System.Data.SqlClient.SqlConnection sql = _systemSecurity.GetConnectionV2(_appSettings.DBType, _appSettings.DBConnectionPath))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.ACCOUNTPROFILEDETAILSQUATUM, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        //param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;
                        // Response res = new Response();
                        // await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                //Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }
                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                mainresponse = new ExternalMainResponse() { Status = "999", Message = ex.Message };
                return mainresponse;
            }
        }
        public async Task<ExternalMainResponse> GetAccountBalanceAsync(AccountBalanceModel accountbalmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountbalmodel);
                UserInfo userInfo = _appSettings.userInfo;
               // _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                
               // using ( SqlConnection sql = new SqlConnection(_connString))
                using (System.Data.SqlClient.  SqlConnection sql = _systemSecurity.GetConnectionV2(_appSettings.DBType, _appSettings.DBConnectionPath))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.ACCOUNTBALANCEQUANTAM, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        //param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;
                       // Response res = new Response();
                       // await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        { 
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                //Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }
                        }
                    }
                }   
                return mainresponse;
            }
            catch (Exception ex)
            {   
                mainresponse = new ExternalMainResponse() {   Status="999" , Message=ex.Message };
                return mainresponse;
            }
        }
        public async Task<ExternalMainResponse> GetQuatamAccountBalanceAsync(AccountVerificationDetails accountbalmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountbalmodel);
                UserInfo userInfo = _appSettings.userInfo;
                // _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                // using ( SqlConnection sql = new SqlConnection(_connString))
                using (System.Data.SqlClient.SqlConnection sql = _systemSecurity.GetConnectionV2(_appSettings.DBType, _appSettings.DBConnectionPath))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.ACCOUNTBALANCEQUANTAM, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        //param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;
                        // Response res = new Response();
                        // await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                //Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }
                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                mainresponse = new ExternalMainResponse() { Status = "999", Message = ex.Message };
                return mainresponse;
            }
        }



        public async Task<MainResponse> GetAccountSignatoriesAsync(AccountSignatories accountSignatories)
        {
            MainResponse mainresponse = new MainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountSignatories);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.ACCOUNTSIGNATORIES, sql))
                    {
                        SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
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
                                    mainresponse = reader.ConvertToObject<MainResponse>();
                                }

                            }

                            mainresponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = "",
                                //strCode = "",
                                //UniqueKey = ""
                            };

                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                return null;
            }

        }


    }
}
