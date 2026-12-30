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
    public class LoansStatusController : ControllerBase
    {


        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<Transaction> _logger;
        private readonly AppSettings _appSettings;
        private readonly IGetLoanAppraisalStatusRepo _getLoanAppraisalStatusRepo;
        private readonly IGetLoanDocumentRepo _getLoanDocumentRepo;
        private readonly IGetLoanScheduleRepo _getLoanScheduleRep;
        private readonly IGetLoanSectorRepo _getloanSectorRep;
       // _getloanSectorRep



        public LoansStatusController(ILogger<Transaction> logger, AppSettings appSettings, ICommonRepo commonRepo, IGetLoanAppraisalStatusRepo GetLoanAppraisalStatusRepo, IGetLoanDocumentRepo GetLoanDocumentRepo, IGetLoanScheduleRepo GetLoanScheduleRepo, IGetLoanSectorRepo GetLoanSectorRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _getLoanAppraisalStatusRepo = GetLoanAppraisalStatusRepo;
             _getLoanDocumentRepo = GetLoanDocumentRepo;
            _getLoanScheduleRep = GetLoanScheduleRepo;

            _getloanSectorRep = GetLoanSectorRepo;
        }
        /// <summary>
        /// LoanAppraisalStatus
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetLoanAppraisalStatus")]
        private async Task<MainResponse> GetLoanAppraisalStatus(LoanAppraisalStatusRequest loanAppraisalStatusRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //onBoardingRequest.MobileNo = Constants.FormatMobile(onBoardingRequest.MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (loanAppraisalStatusRequest != null)
                {
                    //save data to DB
                    mainResponse = await _getLoanAppraisalStatusRepo.GetLoanAppraisalStatusAsync(loanAppraisalStatusRequest);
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
                string strRequest = JsonConvert.SerializeObject(loanAppraisalStatusRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "loanAppraisalStatusRequest",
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
        /// GetLoanDocument
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetLoanDocument")]
        private async Task<MainResponse> GetLoanDocument(LoanDocumentRequest loanDocumentRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //onBoardingRequest.MobileNo = Constants.FormatMobile(onBoardingRequest.MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (loanDocumentRequest != null)
                {
                    //save data to DB
                    mainResponse = await _getLoanDocumentRepo.GetLoanDocumentAsync(loanDocumentRequest);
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
                string strRequest = JsonConvert.SerializeObject(loanDocumentRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "loanDocumentRequest",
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
        /// GetLoanSchedule
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetLoanSchedule")]
        private async Task<MainResponse> GetLoanSchedule(LoanScheduleRequest loanScheduleRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //onBoardingRequest.MobileNo = Constants.FormatMobile(onBoardingRequest.MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (loanScheduleRequest != null)
                {
                    //save data to DB
                    mainResponse = await _getLoanScheduleRep.GetLoanScheduleAsync(loanScheduleRequest);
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
                string strRequest = JsonConvert.SerializeObject(loanScheduleRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "loanScheduleRequest",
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
        /// GetLoanSector
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetLoanSector")]
        private async Task<MainResponse> GetLoanSector(LoanSectorRequest loanSectorRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //onBoardingRequest.MobileNo = Constants.FormatMobile(onBoardingRequest.MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (loanSectorRequest != null)
                {
                    //save data to DB
                    mainResponse = await _getloanSectorRep.GetLoanSectorAsync(loanSectorRequest);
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
                string strRequest = JsonConvert.SerializeObject(loanSectorRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "loanSectorRequest",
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
