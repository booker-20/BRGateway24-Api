using BRGateway24.DataAccess;
using BRGateway24.Helpers;
using BRGateway24.DataAccess;
using BRGateway24.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using SwiftApi.Repository.Security;
using System.Data;

namespace BRGateway24.Repository.Loans
{
    public class LoansRepo : ILoansRepo
    {
        private readonly AppSettings _appSettings;
        public string _connString = string.Empty;
        private readonly ISystemSecurity _systemSecurity;
        public LoansRepo(AppSettings appSettings, ISystemSecurity systemSecurity)
        {
            _appSettings = appSettings;
            _systemSecurity = systemSecurity;
        }
        public async Task<MainResponse> LoanApplicationAsync(LoanApplicationRequest loanApplicationRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanApplicationRequest = JsonConvert.SerializeObject(loanApplicationRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANAPPLICATION, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strloanApplicationRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanRepaymentAsync(LoanRepaymentRequest loanRepaymentRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanRepaymentRequest = JsonConvert.SerializeObject(loanRepaymentRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANREPAYMENT, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strloanRepaymentRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanBalanceAsync(LoanBalanceRequest loanBalanceRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanBalanceRequest = JsonConvert.SerializeObject(loanBalanceRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANBALANCE, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strloanBalanceRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }
        public async Task<MainResponse> GetClientLoansHistoryAsync(CLientBasedOnAccountRequest loanDetailsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanDetailsRequest = JsonConvert.SerializeObject(loanDetailsRequest);
                UserInfo userInfo = _appSettings.userInfo;
               // _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (System.Data.SqlClient.  SqlConnection sql = _systemSecurity.GetConnectionV2(_appSettings.DBType, _appSettings.DBConnectionPath,"Nimble_Gateway"))// new SqlConnection(_connString))
                {
                    
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.ClientLOANHistoryDETAILS, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@Request", SqlDbType.NVarChar, -1);
                        param.Value = strloanDetailsRequest;// userInfo.strBranch;
                        //param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        //param.Value = strloanDetailsRequest;
                        //param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        //param.Value = currentDateTime;
                        //param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        //param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanDetailsAsync(LoanDetailsRequest loanDetailsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanDetailsRequest = JsonConvert.SerializeObject(loanDetailsRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANDETAILS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strloanDetailsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanOnPhonePaymentAsync(LoanOnPhonePaymentRequest loanOnPhonePaymentRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanOnPhonePaymentRequest = JsonConvert.SerializeObject(loanOnPhonePaymentRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANONPHONEPAYMENT, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strloanOnPhonePaymentRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanOnPhoneRequestAsync(LoanOnPhoneRequest loanOnPhoneRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanOnPhoneRequest = JsonConvert.SerializeObject(loanOnPhoneRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANONPHONEREQUEST, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strloanOnPhoneRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> WFLoanApplicationAsync(WFLoanApplicationRequest wFLoanApplicationRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strWFLoanApplicationRequest = JsonConvert.SerializeObject(wFLoanApplicationRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.WFLOANAPPLICATION, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strWFLoanApplicationRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> RejectLoanApplicationAsync(RejectLoanApplicationRequest rejectLoanApplicationRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strRejectLoanApplicationRequest = JsonConvert.SerializeObject(rejectLoanApplicationRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.REJECTLOANAPPLICATION, sql))
                    {
                        SqlParameter param; 
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strRejectLoanApplicationRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> loanRefinanceAsync(LoanRefinance loanrefinance)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanRefinanceRequest = JsonConvert.SerializeObject(loanrefinance);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.ADDLOANREFINANCE, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strloanRefinanceRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> GetCustomerLoansQueryAsync(CustomerLoansQuery customerloansquery)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strCustLoansQuery = JsonConvert.SerializeObject(customerloansquery);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETCUSTOMERLOANSQUERY, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strCustLoansQuery;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanSendRequestCodeAsync(LoanRequestCode loanrequestcode)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strLoanRequestCode = JsonConvert.SerializeObject(loanrequestcode);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand("", sql)) //will update this once I know what it is.
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strLoanRequestCode;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanVerifyRequestAsync(LoanVerifyRequestCode loanverifyrequestcode)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strVerifyRequestCode = JsonConvert.SerializeObject(loanverifyrequestcode);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand("", sql)) //will update this once I know what it is.
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strVerifyRequestCode;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }


        public async Task<MainResponse> GetLoanInitiationDetailAsync(CustomerLoansQuery customerloansquery)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strLoanInitiation = JsonConvert.SerializeObject(customerloansquery);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETCUSTOMERLOANSQUERY, sql)) 
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strLoanInitiation;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }


        public async Task<MainResponse> LoanEmploymentDetailsAsync(LoanEmployementDetailsRequest loanEmployementDetailsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strloanEmploymentDetailsRequest = JsonConvert.SerializeObject(loanEmployementDetailsRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANEMPLOYMENTDETAILS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strloanEmploymentDetailsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> GetWFLoanGuarantorsAsync(GetWFLoanGuarantorsRequest getWFLoanGuarantorsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strgetWFLoanGuarantorsRequest = JsonConvert.SerializeObject(getWFLoanGuarantorsRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETWFLOANGUARANTORS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strgetWFLoanGuarantorsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> GetWFLoanGuaranteedAsync(GetWFLoanGuaranteedRequest getWFLoanGuaranteedRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strgetWFLoanGuaranteedRequest = JsonConvert.SerializeObject(getWFLoanGuaranteedRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETWFLOANGUARANTEED, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strgetWFLoanGuaranteedRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }


        public async Task<MainResponse> GetGuarantorEligibilityAsync(GetGuarantorEligibilityRequest getGuarantorEligibilityRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strgetGuarantorEligibilityRequest = JsonConvert.SerializeObject(getGuarantorEligibilityRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETGUARANTORELIGIBILITY, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strgetGuarantorEligibilityRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanOnPhoneBalanceAsync(LoanOnPhoneBalance LoanOnPhoneBalance)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strLoanOnPhoneBalance = JsonConvert.SerializeObject(LoanOnPhoneBalance);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANONPHONEBALANCE, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strLoanOnPhoneBalance;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> LoanOnPhoneLimitAsync(LoanOnPhoneLimit LoanOnPhoneLimit)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strLoanOnPhoneLimit = JsonConvert.SerializeObject(LoanOnPhoneLimit);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANONPHONELIMIT, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strLoanOnPhoneLimit;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> MaintainLoanDocumentsAsync(MaintainLoanDocumentsRequest maintainLoanDocumentsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strMaintainLoanDocumentsRequest = JsonConvert.SerializeObject(maintainLoanDocumentsRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.MAINTAINLOANDOCUMENTS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strMaintainLoanDocumentsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> GetLoanBoardCommitteeAsync()
        {
            MainResponse mainResponse = new MainResponse();
            try
            {                
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.LOANBOARDCOMMITTEE, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;                        
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> MaintainGuarantorsAsync(MaintainGuarantorsRequest maintainGuarantorsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strMaintainLoanDocumentsRequest = JsonConvert.SerializeObject(maintainGuarantorsRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.MAINTAINGUARATORS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strMaintainLoanDocumentsRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }


        public async Task<MainResponse> ConsolidatedLoansAsync(ConsolidatedLoans consolidatedLoans)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strconsolidatedLoansRequest = JsonConvert.SerializeObject(consolidatedLoans);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.CONSOLIDATIONDETAILS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strconsolidatedLoansRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;

                        Response res = new Response();
                        if (sql.State != ConnectionState.Open)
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
                Serilog.Log.Error(ex, "LoansRepo failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

    }
}

