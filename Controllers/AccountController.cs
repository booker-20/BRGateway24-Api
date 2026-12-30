
using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.AccountRepo;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;

namespace BRGateway24.Controllers
{


    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]

    public class AccountController : ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<AccountController> _logger;
        private readonly AppSettings _appSettings;
        private readonly IAccountRepo _accountRepo;


        public AccountController(ILogger<AccountController> logger, AppSettings appSettings, ICommonRepo commonRepo, IAccountRepo accountRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _accountRepo = accountRepo;
        }
        [HttpPost("GetAccountsList")]
        public async Task<ExternalResponse> GetAccountsList(AccountVerificationDetails accountdetailsmodel)
        {
            ExternalMainResponse mainResponse = new ExternalMainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (accountdetailsmodel != null)
                {
                    //save data to DB
                    mainResponse = await _accountRepo.GetAccountsList(accountdetailsmodel);

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponses();
                }

                ////////////////////Log these details start ///////////////////
                string strRequest = JsonConvert.SerializeObject(accountdetailsmodel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetAccountsList",
                    Request = strRequest,
                    Response = strResponse
                };

                await _commonRepo.APIAuditLogAsync(reqAudit);
                ////////////////////Log these details end ////////////////

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }
            ExternalResponse nn = new ExternalResponse()
            {
                Message = mainResponse.Message,
                OutputJSON = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
                    mainResponse.OutputJSON == null ? "[]" : mainResponse.OutputJSON.ToString()
                ),//JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
                Status = mainResponse.Status,
                MessageID = mainResponse.MessageID
            };
            return nn;
        }
        [HttpPost("GetAccountTransactionHistory")]
        public async Task<ExternalResponse> GetAccountTransactionHistory(AccountTransactionHistory accountdetailsmodel)
        {
            ExternalMainResponse mainResponse = new ExternalMainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (accountdetailsmodel != null)
                {
                    //save data to DB
                    mainResponse = await _accountRepo.GetAccountTransactionHistory(accountdetailsmodel);

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponses();
                }

                ////////////////////Log these details start ///////////////////
                string strRequest = JsonConvert.SerializeObject(accountdetailsmodel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetAccountTransactionHistory",
                    Request = strRequest,
                    Response = strResponse
                };

                await _commonRepo.APIAuditLogAsync(reqAudit);
                ////////////////////Log these details end ////////////////

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }
            ExternalResponse nn = new ExternalResponse()
            {
                Message = mainResponse.Message,
                OutputJSON = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
                    mainResponse.OutputJSON == null ? "[]" : mainResponse.OutputJSON.ToString()
                ),//JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
                Status = mainResponse.Status,
                MessageID = mainResponse.MessageID

            };
            return nn;
        }

        [HttpPost("GetAccountVerificationDetails")]
        public async Task<ExternalResponse> GetAccountVerificationDetails(AccountVerificationDetails accountdetailsmodel)
        {
            ExternalMainResponse mainResponse = new ExternalMainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (accountdetailsmodel != null)
                {
                    //save data to DB
                    mainResponse = await _accountRepo.GetAccountVerificationDetailsAsync(accountdetailsmodel);

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponses();
                }

                ////////////////////Log these details start ///////////////////
                string strRequest = JsonConvert.SerializeObject(accountdetailsmodel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetAccountVerificationDetails",
                    Request = strRequest,
                    Response = strResponse
                };

                await _commonRepo.APIAuditLogAsync(reqAudit);
                ////////////////////Log these details end ////////////////

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }
            ExternalResponse nn = new ExternalResponse()
            {
                Message = mainResponse.Message,
                OutputJSON = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
                    mainResponse.OutputJSON == null ? "[]" : mainResponse.OutputJSON.ToString()
                ),//JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
                Status = mainResponse.Status,
                MessageID = mainResponse.MessageID

            };
            return nn;
        }

        [HttpPost("GetKYCFromAccount")]
        public async Task<ExternalResponse> GetKYCFromAccount(AccountVerificationDetails accountbalmodel)
        {
            ExternalMainResponse mainResponse = new ExternalMainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;
            try
            {

                if (accountbalmodel != null)
                {
                    //save data to DB
                    mainResponse = await _accountRepo.GetKYCFromAccountAsync(accountbalmodel);

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponses();
                }

                ////////////////////Log these details start ///////////////////
                string strRequest = JsonConvert.SerializeObject(accountbalmodel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetKYCFromAccount",
                    Request = strRequest,
                    Response = strResponse
                };

                await _commonRepo.APIAuditLogAsync(reqAudit);
                ////////////////////Log these details end ////////////////

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }

            ExternalResponse nn = new ExternalResponse()
            {
                Message = mainResponse.Message,
                OutputJSON = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
                    mainResponse.OutputJSON == null ? "[]" : mainResponse.OutputJSON.ToString()
                ),//JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "",  
                Status = mainResponse.Status,
                MessageID = mainResponse.MessageID

            };
            return nn;
            //ExternalMainResponse mainResponse = new ExternalMainResponse();
            //Response response = new Response();
            //UserInfo userInfo = new UserInfo();

            //string OurBranchID = string.Empty;

            //try
            //{

            //    if (accountbalmodel != null)
            //    {

            //        mainResponse = await _accountRepo.GetKYCFromAccountAsync(accountbalmodel);

            //    }
            //    else
            //    {
            //        mainResponse = _commonRepo.InvokeResponses();
            //    }

            //    ////////////////////Log these details start ///////////////////
            //    string strRequest = JsonConvert.SerializeObject(accountbalmodel);
            //    string strResponse = JsonConvert.SerializeObject(mainResponse);
            //    string auditID = Guid.NewGuid().ToString();
            //    APIAuditLogRequest reqAudit = new APIAuditLogRequest()
            //    {
            //        Action = "POST",
            //        AuditID = auditID,
            //        DetailRecords = "",
            //        MethodName = "GetKYCFromAccount",
            //        Request = strRequest,
            //        Response = strResponse
            //    };

            //    await _commonRepo.APIAuditLogAsync(reqAudit);
            //    ////////////////////Log these details end ////////////////

            //}
            //catch (Exception ex)
            //{
            //    Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            //}
            //ExternalResponse nn = new ExternalResponse()
            //{
            //    Message = mainResponse.Message,
            //    OutputJSON = JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
            //    Status = mainResponse.Status

            //};


            //return nn;
        }

        [HttpPost("GetClientLoanHistory")]
        public async Task<ExternalResponse> GetClientLoanHistory(AccountVerificationDetails accountbalmodel)
        {
            ExternalMainResponse mainResponse = new ExternalMainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;
            try
            {

                if (accountbalmodel != null)
                {
                    //save data to DB
                    mainResponse = await _accountRepo.GetClientLoanHistory(accountbalmodel);

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponses();
                }

                ////////////////////Log these details start ///////////////////
                string strRequest = JsonConvert.SerializeObject(accountbalmodel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetClientLoanHistory",
                    Request = strRequest,
                    Response = strResponse
                };

                await _commonRepo.APIAuditLogAsync(reqAudit);
                ////////////////////Log these details end ////////////////

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }

            ExternalResponse nn = new ExternalResponse()
            {
                Message = mainResponse.Message,
                OutputJSON = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
        mainResponse.OutputJSON!.ToString()
    ),//JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
                Status = mainResponse.Status

            };
            return nn;
            //ExternalMainResponse mainResponse = new ExternalMainResponse();
            //Response response = new Response();
            //UserInfo userInfo = new UserInfo();

            //string OurBranchID = string.Empty;

            //try
            //{

            //    if (accountbalmodel != null)
            //    {

            //        mainResponse = await _accountRepo.GetKYCFromAccountAsync(accountbalmodel);

            //    }
            //    else
            //    {
            //        mainResponse = _commonRepo.InvokeResponses();
            //    }

            //    ////////////////////Log these details start ///////////////////
            //    string strRequest = JsonConvert.SerializeObject(accountbalmodel);
            //    string strResponse = JsonConvert.SerializeObject(mainResponse);
            //    string auditID = Guid.NewGuid().ToString();
            //    APIAuditLogRequest reqAudit = new APIAuditLogRequest()
            //    {
            //        Action = "POST",
            //        AuditID = auditID,
            //        DetailRecords = "",
            //        MethodName = "GetKYCFromAccount",
            //        Request = strRequest,
            //        Response = strResponse
            //    };

            //    await _commonRepo.APIAuditLogAsync(reqAudit);
            //    ////////////////////Log these details end ////////////////

            //}
            //catch (Exception ex)
            //{
            //    Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            //}
            //ExternalResponse nn = new ExternalResponse()
            //{
            //    Message = mainResponse.Message,
            //    OutputJSON = JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
            //    Status = mainResponse.Status

            //};


            //return nn;
        }
        /// <summary>
        /// Get Account balance
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetAccountBalance")]
        public async Task<ExternalResponse> GetAccountBalance(AccountVerificationDetails accountbalmodel)
        {
            ExternalMainResponse mainResponse = new ExternalMainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (accountbalmodel != null)
                {

                    mainResponse = await _accountRepo.GetQuatamAccountBalanceAsync(accountbalmodel);

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponses();
                }

                ////////////////////Log these details start ///////////////////
                string strRequest = JsonConvert.SerializeObject(accountbalmodel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetAccountBalance",
                    Request = strRequest,
                    Response = strResponse
                };

                await _commonRepo.APIAuditLogAsync(reqAudit);
                ////////////////////Log these details end ////////////////

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }
            ExternalResponse nn = new ExternalResponse()
            {
                Message = mainResponse.Message,
                OutputJSON = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
        mainResponse.OutputJSON!.ToString()
    ),// JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
                Status = mainResponse.Status,
                MessageID = mainResponse.MessageID

            };


            return nn;
        }


        /// <summary>
        /// Get Account details
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetSignatoryAccounts")]
        private async Task<MainResponse> GetSignatoryAccounts(AccountSignatories accountSignatories)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (accountSignatories != null)
                {
                    //save data to DB
                    mainResponse = await _accountRepo.GetAccountSignatoriesAsync(accountSignatories);

                    if (mainResponse != null)
                    {
                        mainResponse = new MainResponse()
                        {
                            resp = new Response()
                            {
                                OutputJSON = mainResponse.resp.OutputJSON,
                                Status = mainResponse.resp.Status,
                                Message = mainResponse.resp.Message
                            }
                        };
                    }
                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();
                }

                ////////////////////Log these details start ///////////////////
                string strRequest = JsonConvert.SerializeObject(accountSignatories);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetAccountSignatories",
                    Request = strRequest,
                    Response = strResponse
                };

                await _commonRepo.APIAuditLogAsync(reqAudit);
                ////////////////////Log these details end ////////////////

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }

            return mainResponse;
        }



    }
}
