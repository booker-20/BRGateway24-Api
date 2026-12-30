  using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Loans;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;

namespace BRGateway24.Controllers
{
    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<LoanController> _logger;
        private readonly AppSettings _appSettings;
        private readonly ILoansRepo _loanRepo;
        public LoanController(ILogger<LoanController> logger, ICommonRepo commonRepo, AppSettings appSettings, ILoansRepo loanRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _loanRepo = loanRepo;
        }

        /// <summary>
        /// Loan Application
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanApplication")]
        private async Task<MainResponse> LoanApplication(LoanApplicationRequest loanApplicationRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanApplicationRequest is not null)
                {
                    mainResponse = await _loanRepo.LoanApplicationAsync(loanApplicationRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanApplicationRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = " Loan Application",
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
        /// LoanRePayment
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanRepayment")]
        private async Task<MainResponse> LoanRePayment(LoanRepaymentRequest loanRepaymentRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanRepaymentRequest is not null)
                {
                    mainResponse = await _loanRepo.LoanRepaymentAsync(loanRepaymentRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanRepaymentRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "LoanRepayment",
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
        /// LoanBalance
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanBalance")]
        private async Task<MainResponse> LoanBalanceAsync(LoanBalanceRequest loanBalanceRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanBalanceRequest is not null)
                {
                    mainResponse = await _loanRepo.LoanBalanceAsync(loanBalanceRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanBalanceRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "LoanBalance",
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


        [HttpPost("GetClientLoanHistory")]
        public async Task<MainResponse> GetClientLoanHistoryAsync(CLientBasedOnAccountRequest loanDetailsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanDetailsRequest is not null)
                {
                    mainResponse = await _loanRepo.GetClientLoansHistoryAsync(loanDetailsRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanDetailsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "LoanDetails",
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
        /// LoanDetails
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanDetails")]
        public async Task<MainResponse> LoanDetailsAsync(LoanDetailsRequest loanDetailsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanDetailsRequest is not null)
                {
                    mainResponse = await _loanRepo.LoanDetailsAsync(loanDetailsRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanDetailsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "LoanDetails",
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
        /// Loan On Phone Payment
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanOnPhonePayment")]
        private async Task<MainResponse> LoanOnPhonePayment(LoanOnPhonePaymentRequest loanOnPhonePaymentRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanOnPhonePaymentRequest is not null)
                {
                    mainResponse = await _loanRepo.LoanOnPhonePaymentAsync(loanOnPhonePaymentRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanOnPhonePaymentRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Loan On Phone Payment",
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
        /// Loan On Phone Request
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanOnPhoneRequest")]
        private async Task<MainResponse> LoanOnPhoneRequest(LoanOnPhoneRequest loanOnPhoneRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanOnPhoneRequest is not null)
                {
                    mainResponse = await _loanRepo.LoanOnPhoneRequestAsync(loanOnPhoneRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanOnPhoneRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Loan On Phone Request",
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
        /// Workflow Loan Application
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("WFLoanApplication")]
        private async Task<MainResponse> WFLoanApplication(WFLoanApplicationRequest wFLoanApplicationRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (wFLoanApplicationRequest is not null)
                {
                    mainResponse = await _loanRepo.WFLoanApplicationAsync(wFLoanApplicationRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(wFLoanApplicationRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Workflow Loan Application",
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
        /// Reject Loan Application
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("RejectLoanApplication")]
        private async Task<MainResponse> RejectLoanApplication(RejectLoanApplicationRequest rejectLoanApplicationRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (rejectLoanApplicationRequest is not null)
                {
                    mainResponse = await _loanRepo.RejectLoanApplicationAsync(rejectLoanApplicationRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(rejectLoanApplicationRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Reject Loan Application",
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

        [HttpPost("LoanRefinance")]
        private async Task<MainResponse> LoanRefinance(LoanRefinance loanrefinance)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanrefinance is not null)
                {
                    mainResponse = await _loanRepo.loanRefinanceAsync(loanrefinance);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanrefinance);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "LoanRefinance",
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

        [HttpPost("GetCustomerLoansQuery")]
        private async Task<MainResponse> GetCustomerLoansQuery(CustomerLoansQuery customerloansquery)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (customerloansquery is not null)
                {
                    mainResponse = await _loanRepo.GetCustomerLoansQueryAsync(customerloansquery);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(customerloansquery);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetCustomerLoansQuery",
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

        [HttpPost("LoanSendRequestCode")]
        private async Task<MainResponse> LoanSendRequestCode(LoanRequestCode loanrequestcode)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanrequestcode is not null)
                {
                    mainResponse = await _loanRepo.LoanSendRequestCodeAsync(loanrequestcode);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanrequestcode);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "LoanSendRequestCode",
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


        [HttpPost("LoanVerifyRequest")]
        private async Task<MainResponse> LoanVerifyRequest(LoanVerifyRequestCode loanverifyrequestcode)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanverifyrequestcode is not null)
                {
                    mainResponse = await _loanRepo.LoanVerifyRequestAsync(loanverifyrequestcode);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanverifyrequestcode);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "LoanVerifyRequest",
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
        /// Loan Employment Details
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanEmployementDetails")]
        private async Task<MainResponse> LoanEmployementDetails(LoanEmployementDetailsRequest loanEmployementDetailsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (loanEmployementDetailsRequest is not null)
                {
                    mainResponse = await _loanRepo.LoanEmploymentDetailsAsync(loanEmployementDetailsRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanEmployementDetailsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Loan Employment Details",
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
        /// Get WF Loan Guarantors 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetWFLoanGuarantors")]
        private async Task<MainResponse> GetWFLoanGuarantors(GetWFLoanGuarantorsRequest getWFLoanGuarantorsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (getWFLoanGuarantorsRequest is not null)
                {
                    mainResponse = await _loanRepo.GetWFLoanGuarantorsAsync(getWFLoanGuarantorsRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(getWFLoanGuarantorsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Get WF Loan Guarantors",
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
        /// Get WF Loan Guaranteed Request         /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetWFLoanGuaranteed")]
        private async Task<MainResponse> GetWFLoanGuaranteed(GetWFLoanGuaranteedRequest getWFLoanGuaranteedRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (getWFLoanGuaranteedRequest is not null)
                {
                    mainResponse = await _loanRepo.GetWFLoanGuaranteedAsync(getWFLoanGuaranteedRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(getWFLoanGuaranteedRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Get WF Loan Guaranteed",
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
        /// Get Guarantor Eligibility         /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetGuarantorEligibility")]
        private async Task<MainResponse> GetGuarantorEligibility(GetGuarantorEligibilityRequest getGuarantorEligibilityRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (getGuarantorEligibilityRequest is not null)
                {
                    mainResponse = await _loanRepo.GetGuarantorEligibilityAsync(getGuarantorEligibilityRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(getGuarantorEligibilityRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Get Guarantor Eligibility",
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
        /// Loan On Phone Balance
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanOnPhoneBalance")]
        private async Task<MainResponse> LoanOnPhoneBalance(LoanOnPhoneBalance LoanOnPhoneBalance)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (LoanOnPhoneBalance is not null)
                {
                    mainResponse = await _loanRepo.LoanOnPhoneBalanceAsync(LoanOnPhoneBalance);
                    if (mainResponse?.resp is not null)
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
                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(LoanOnPhoneBalance);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Loan On Phone Balance",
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
        /// Loan On PhoneLimit
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("LoanOnPhoneLimit")]
        private async Task<MainResponse> LoanOnPhoneLimit(LoanOnPhoneLimit LoanOnPhoneLimit)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (LoanOnPhoneLimit is not null)
                {
                    mainResponse = await _loanRepo.LoanOnPhoneLimitAsync(LoanOnPhoneLimit);
                    if (mainResponse?.resp is not null)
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
                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(LoanOnPhoneLimit);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Loan On Phone Limit",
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
        /// Maintain Loan Documents
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("MaintainLoanDocuments")]
        private async Task<MainResponse> MaintainLoanDocuments(MaintainLoanDocumentsRequest maintainLoanDocumentsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (maintainLoanDocumentsRequest is not null)
                {
                    mainResponse = await _loanRepo.MaintainLoanDocumentsAsync(maintainLoanDocumentsRequest);
                    if (mainResponse != null)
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
                string strRequest = JsonConvert.SerializeObject(maintainLoanDocumentsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Maintain Loan Documents",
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

        [HttpPost("MaintainGuarantors")]
        private async Task<MainResponse> MaintainGuarantors(MaintainGuarantorsRequest maintainGuarantorsRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (maintainGuarantorsRequest != null)
                {
                    mainResponse = await _loanRepo.MaintainGuarantorsAsync(maintainGuarantorsRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(maintainGuarantorsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Maintain Guarantors",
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

        [HttpPost("ConsolidatedLoans")]
        private async Task<MainResponse> ConsolidatedLoans(ConsolidatedLoans consolidatedLoans)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (consolidatedLoans != null)
                {
                    mainResponse = await _loanRepo.ConsolidatedLoansAsync(consolidatedLoans);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(consolidatedLoans);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "consolidated Loans",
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
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetLoanBoardCommittee")]
        private async Task<MainResponse> GetLoanBoardCommittee()
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                //if (maintainLoanDocumentsRequest is not null)
                //{
                    mainResponse = await _loanRepo.GetLoanBoardCommitteeAsync();
                    if (mainResponse != null)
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

                //}
                //else
                //{
                //    mainResponse = _commonRepo.InvokeResponse();
                //}
                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject("");
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Maintain Loan Documents",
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
