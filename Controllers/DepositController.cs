using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Deposits;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;

namespace BRGateway24.Controllers
{
    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class DepositController : Controller
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<DepositController> _logger;
        private readonly AppSettings _appSettings;
        private readonly IDepositsRepo _depositRepo;
        public DepositController(ILogger<DepositController> logger, ICommonRepo commonRepo, AppSettings appSettings, IDepositsRepo depositRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _depositRepo = depositRepo;
        }
        /// <summary>
        /// Add Fixed Deposit Account 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddFixedDeposit")]
        private async Task<MainResponse> AddFixedDeposit(AddFDAccountRequest addFDAccountRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (addFDAccountRequest is not null)
                {
                    mainResponse = await _depositRepo.AddFDAccountAsync(addFDAccountRequest);
                    if (mainResponse is not null)
                    {
                        mainResponse = new MainResponse()
                        {
                            resp = new Response()
                            {
                                Status = mainResponse.resp.Status,
                                OutputJSON = mainResponse.resp.OutputJSON,
                                Message = mainResponse.resp.Message
                            }
                        };
                    }

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();
                }
                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(addFDAccountRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Add Fixed Deposit Account",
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

        /// <summary>
        /// Get FD Accounts
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetFDAccounts")]
        private async Task<MainResponse> GetFDAccounts(GetFDAccountsRequest getFDAccountsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (getFDAccountsRequest is not null)
                {
                    mainResponse = await _depositRepo.GetFDAccountsAsync(getFDAccountsRequest);
                    if (mainResponse is not null)
                    {
                        mainResponse = new MainResponse()
                        {
                            resp = new Response()
                            {
                                Status = mainResponse.resp.Status,
                                OutputJSON = mainResponse.resp.OutputJSON,
                                Message = mainResponse.resp.Message
                            }
                        };
                    }

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();
                }
                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(getFDAccountsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Get FD Accounts",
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

        /// <summary>
        /// stop FD 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("StopFD")]
        private async Task<MainResponse> StopFD(StopFDAccountsRequest stopFDAccountsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (stopFDAccountsRequest is not null)
                {
                    mainResponse = await _depositRepo.StopFDAccountsAsync(stopFDAccountsRequest);
                    if (mainResponse is not null)
                    {
                        mainResponse = new MainResponse()
                        {
                            resp = new Response()
                            {
                                Status = mainResponse.resp.Status,
                                OutputJSON = mainResponse.resp.OutputJSON,
                                Message = mainResponse.resp.Message
                            }
                        };
                    }

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();
                }
                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(stopFDAccountsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "stop FD Accounts",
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



        /// <summary>
        /// stop FD 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("FDCalculator")]
        private async Task<MainResponse> FDCalculator(FDCalculator fdCalculator)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (fdCalculator is not null)
                {
                    mainResponse = await _depositRepo.FDCalculatorAsync(fdCalculator);
                    if (mainResponse is not null)
                    {
                        mainResponse = new MainResponse()
                        {
                            resp = new Response()
                            {
                                Status = mainResponse.resp.Status,
                                OutputJSON = mainResponse.resp.OutputJSON,
                                Message = mainResponse.resp.Message
                            }
                        };
                    }

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();
                }
                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(fdCalculator);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "stop FD Accounts",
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



        /// <summary>
        /// GoalBased saving
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GoalBasedSaving")]
        private async Task<MainResponse> GoalBasedSaving(GoalBasedSavingRequest goalBasedSavingRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (goalBasedSavingRequest is not null)
                {
                    mainResponse = await _depositRepo.GoalBasedSavingAsync(goalBasedSavingRequest);
                    if (mainResponse is not null)
                    {
                        mainResponse = new MainResponse()
                        {
                            resp = new Response()
                            {
                                Status = mainResponse.resp.Status,
                                OutputJSON = mainResponse.resp.OutputJSON,
                                Message = mainResponse.resp.Message
                            }
                        };
                    }

                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();
                }
                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(goalBasedSavingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Get FD Accounts",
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
