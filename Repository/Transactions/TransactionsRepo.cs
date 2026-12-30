using BRGateway24.DataAccess;
using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using SeCy;
using SwiftApi.Repository.Security;
using System.Data;

namespace BRGateway24.Repository.Transactions
{
    public class TransactionsRepo : ITransactionsRepo
    {
        private readonly AppSettings _appSettings;
        public string _connString = string.Empty;
        private readonly ICommonRepo _commonRepo;
        private readonly ISystemSecurity _systemSecurity;

        public TransactionsRepo(AppSettings appSettings, ISystemSecurity systemSecurity, ICommonRepo commonRepo )
        {
            _appSettings = appSettings;
            _systemSecurity = systemSecurity;
            _commonRepo = commonRepo;
        }
        public async Task<ExternalMainResponse> MultiTransferTransaction(MultiTransaction accountdetailsmodel)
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
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.MultiTransactionQuantam, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;
                        cmd.CommandTimeout = 600;
                        cmd.CommandType = CommandType.StoredProcedure;
                        //  param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //  param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 8000);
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
        public async Task<ExternalMainResponse> SingleTransferTransaction(SingleTransaction accountdetailsmodel)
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
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.SingleTransactionQuantam, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;
                        cmd.CommandTimeout = 600;
                        cmd.CommandType = CommandType.StoredProcedure;
                        //  param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //  param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, -1);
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
        public async Task<MainResponse> InternalTransferAsync(InternalTransferRequest InternalTransferRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strInternalTransferRequest = JsonConvert.SerializeObject(InternalTransferRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.INTERNALTRANSFER, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strInternalTransferRequest;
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

                            //if (res.Status == "000" || res.Status == "999")
                            //{
                            //    while (await reader.ReadAsync())
                            //    {
                            //        mainResponse = reader.ConvertToObject<MainResponse>();
                            //    }

                            //}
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
                mainResponse = new MainResponse()
                {
                    OurBranchID = "",
                    resp = new Response()
                    {
                        Status = "999",
                        Message = "Fail",
                        OutputJSON = "{\"Details\":[{\"Error\":\"Transaction Failed.  try again later[2120]\"}]}"
                    }
                };

                var payload = new
                {
                    Type = ex.GetType().FullName,
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    Source = ex.Source,
                    TargetSite = ex.TargetSite?.Name,      // <= string, no cycles
                    Inner = ex.InnerException == null ? null : new
                    {
                        Type = ex.InnerException.GetType().FullName,
                        ex.InnerException.Message,
                        ex.InnerException.StackTrace
                    }
                };
                string jsonEx = JsonConvert.SerializeObject(payload, Formatting.Indented);
                string strRequest = JsonConvert.SerializeObject(InternalTransferRequest);
                string strResponse = jsonEx;
                string auditID = Guid.NewGuid().ToString();

                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Internal Transfer",
                    Request = strRequest,
                    Response = strResponse
                };


                await _commonRepo.APIAuditLogAsync(reqAudit);
                return mainResponse;
            }
        }
        private async Task<MainResponse> InternalTransferAsync1(InternalTransferRequest InternalTransferRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strInternalTransferRequest = JsonConvert.SerializeObject(InternalTransferRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.INTERNALTRANSFER, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strInternalTransferRequest;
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
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> FundsTransferRTGSAsync(FundsTransferRTGSRequest fundsTransferRTGSRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strFundsTransferRTGSRequest = JsonConvert.SerializeObject(fundsTransferRTGSRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.FUNDSTRANSFERRTGS, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strFundsTransferRTGSRequest;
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
                                OurBranchID = "",

                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> TransactionReversalAsync(TransactionReversalRequest transactionReversalRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strTransactionReversalRequest = JsonConvert.SerializeObject(transactionReversalRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.TRANSACTIONREVERSAL, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strTransactionReversalRequest;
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
                                OurBranchID = "",
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }
        public async Task<MainResponse> EFTTransferAsync(EFTTransferRequest eFTTransferRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strEFTTransferRequest = JsonConvert.SerializeObject(eFTTransferRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.EFTTRANSFER, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strEFTTransferRequest;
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
                                OurBranchID = "",
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> BatchIBTrxAsync(BatchIBTrxRequest batchIBRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strbatchIBRequest = JsonConvert.SerializeObject(batchIBRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.BATCHIB, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strbatchIBRequest;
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
                                OurBranchID = "",
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> CardlessWithdrawalAsync(CardlessWithdrawal cardlessWithdrawal)
        {
            string Token = string.Empty;
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strRequest = JsonConvert.SerializeObject(cardlessWithdrawal);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                //Token = Constants.Encrypt(cardlessWithdrawal.SenderMobile + cardlessWithdrawal.SenderAccount);
                //Token = Constants.GenerateUniqueToken(10);

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.CARDLESSWITHDRWAL, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;
                        param = cmd.Parameters.Add("@Token", SqlDbType.NVarChar, 100);
                        param.Value = @Token;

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
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }


        public async Task<MainResponse> AgentCardlessWithdrawalAsync(AgentCardlessWithdrawal agentcardlessWithdrawal)
        {
            string Token = string.Empty;
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strRequest = JsonConvert.SerializeObject(agentcardlessWithdrawal);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                //Token = Constants.Encrypt(cardlessWithdrawal.SenderMobile + cardlessWithdrawal.SenderAccount);
                //Token = Constants.GenerateUniqueToken(10);

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.AGENTCARDLESSWITHDRWAL, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strRequest;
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
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }
        public async Task<MainResponse> AgentCardlessWithdrawalValidateAsync(AgentCardlessWithdrawalValidate agentCardlessWithdrawalValidate)
        {
            string Token = string.Empty;
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strRequest = JsonConvert.SerializeObject(agentCardlessWithdrawalValidate);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                //Token = Constants.Encrypt(cardlessWithdrawal.SenderMobile + cardlessWithdrawal.SenderAccount);
                //Token = Constants.GenerateUniqueToken(10);

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.AgentCardlessWithdrawalValidate, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strRequest;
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
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }
        public async Task<MainResponse> CardlessWithdrawalReedemAsync(CardlessWithdrawalReedem cardlessWithdrawal)
        {
            string Token = string.Empty;
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strRequest = JsonConvert.SerializeObject(cardlessWithdrawal);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.CARDLESSWITHDRWALREEDEM, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;
                        //param = cmd.Parameters.Add("@Token", SqlDbType.NVarChar, 100);
                        //param.Value = cardlessWithdrawal.Token;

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
                                OurBranchID = ""
                            };
                        }
                    }
                }
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }


        public async Task<MainResponse> GetExchangeRatesAsync(GetExchangeRatesRequest getExchangeRatesRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strGetExchangeRatesRequest = JsonConvert.SerializeObject(getExchangeRatesRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETEXCHANGERATES, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strGetExchangeRatesRequest;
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
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
                mainResponse.resp = new Response()
                {
                    Status = "999",
                    Message = "Fail",
                    OutputJSON = ex.Message
                };
                return mainResponse;
            }
        }

        public async Task<MainResponse> GetTradeFinanceRequestAsync(GetTradeFinanceRequest getTradeFinanceRequest)
        {
            MainResponse mainResponse = new MainResponse();
            try
            {
                string strGetExchangeRatesRequest = JsonConvert.SerializeObject(getTradeFinanceRequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETTRADEFINANCE, sql))
                    {
                        SqlParameter param;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, -1);
                        param.Value = strGetExchangeRatesRequest;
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
                Serilog.Log.Error(ex, "TransactionReversalAsync failed");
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
