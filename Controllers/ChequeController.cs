using BRGateway24.Helpers;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Cheque;
using Microsoft.AspNetCore.Mvc;
using BRGateway24.Models;
using Newtonsoft.Json;
using System.Reflection;
using System.Threading.Tasks;
using System;

namespace BRGateway24.Controllers
{

    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class ChequeController : ControllerBase
    {

        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<ChequeController> _logger;
        private readonly AppSettings _appSettings;
        private readonly IChequeRepo _ChequeRepo;

        public ChequeController(ILogger<ChequeController> logger, AppSettings appSettings, ICommonRepo commonRepo, IChequeRepo ChequeRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _ChequeRepo = ChequeRepo;
        }
        /// <summary>
        /// Cheques 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("RequestChequeBook")]
        private async Task<MainResponse> RequestChequeBook(ChequeBookRequest chequebookrequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (chequebookrequest is not null)
                {
                    mainResponse = await _ChequeRepo.RequestChequeBookAsync(chequebookrequest);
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
                string strRequest = JsonConvert.SerializeObject(chequebookrequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "RequestChequeBook",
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
        /// Cheques 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetBranch")]
        private async Task<MainResponse> GetBranch(GetBranch getBranch)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (getBranch is not null)
                {
                    mainResponse = await _ChequeRepo.RequestgetBranchAsync(getBranch);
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
                string strRequest = JsonConvert.SerializeObject(getBranch);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "RequestChequeBook",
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

        [HttpPost("StopChequePayment")]
        private async Task<MainResponse> StopChequePayment(StopChequePayment stopchequepayment)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (stopchequepayment is not null)
                {
                    mainResponse = await _ChequeRepo.StopChequePaymentAsync(stopchequepayment);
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
                string strRequest = JsonConvert.SerializeObject(stopchequepayment);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "StopChequePayment",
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


        [HttpPost("GetChequeStatus")]
        private async Task<MainResponse> GetChequeStatus(GetChequeStatus GetChequeStatus)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (GetChequeStatus is not null)
                {
                    mainResponse = await _ChequeRepo.GetChequeStatusAsync(GetChequeStatus);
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
                string strRequest = JsonConvert.SerializeObject(GetChequeStatus);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetChequeStatus",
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


        [HttpPost("NotifyLostCheque")]
        private async Task<MainResponse> NotifyLostCheque(NotifyLostCheque NotifyLostCheque)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (NotifyLostCheque is not null)
                {
                    mainResponse = await _ChequeRepo.NotifyLostChequeAsync(NotifyLostCheque);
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
                string strRequest = JsonConvert.SerializeObject(GetChequeStatus);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "NotifyLostCheque",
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
