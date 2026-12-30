using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Client;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Customers;
using BRGateway24.Repository.Transactions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;


namespace BRGateway24.Controllers
{

    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class Transaction : ControllerBase
    {


        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<Transaction> _logger;
        private readonly AppSettings _appSettings;
        private readonly IMiniStatementRepo _MiniStatementRepo;
        private readonly IGetStatementRepo _GetStatementRepo;
        private readonly IGetMonthlyStatementRepo _GetMonthlyStatementRepo;
        //_GetMonthlyStatementRepo

        public Transaction(ILogger<Transaction> logger, AppSettings appSettings, ICommonRepo commonRepo, IMiniStatementRepo MiniStatementRepo, IGetStatementRepo GetStatementRepo, IGetMonthlyStatementRepo GetMonthlyStatementRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _MiniStatementRepo = MiniStatementRepo;
            _GetStatementRepo = GetStatementRepo;
            _GetMonthlyStatementRepo = GetMonthlyStatementRepo;
        }

        /// <summary>
        /// MiniStatement 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetMiniStatement")]
        private async Task<MainResponse> GetMiniStatement(MiniStatementRequest miniStatementRequest)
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

                if (miniStatementRequest != null)
                {
                    //save data to DB
                    mainResponse = await _MiniStatementRepo.GetMiniStatementAsync(miniStatementRequest);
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
                string strRequest = JsonConvert.SerializeObject(miniStatementRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "miniStatement",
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
        /// Statement 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetStatement")]
        private async Task<MainResponse> GetStatement(GetStatementRequest getStatementRequest)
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

                if (getStatementRequest != null)
                {
                    //save data to DB
                    mainResponse = await _GetStatementRepo.GetStatementAsync(getStatementRequest);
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
                string strRequest = JsonConvert.SerializeObject(getStatementRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Statement",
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
    /// GetMonthlyStatement 
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost("GetMonthlyStatement")]
        private async Task<MainResponse> GetMonthlyStatement(MonthlyStatementRequest monthlyStatementRequest)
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
            if (monthlyStatementRequest != null)
            {
                //save data to DB
                mainResponse = await _GetMonthlyStatementRepo.GetMonthlyStatementAsync(monthlyStatementRequest);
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
            string strRequest = JsonConvert.SerializeObject(monthlyStatementRequest);
            string strResponse = JsonConvert.SerializeObject(mainResponse);
            string auditID = Guid.NewGuid().ToString();
            APIAuditLogRequest reqAudit = new APIAuditLogRequest()
            {
                Action = "POST",
                AuditID = auditID,
                DetailRecords = "",
                MethodName = "Statement",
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
        /// Statement 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetFullStatement")]
        private async Task<MainResponse> GetFullStatementAsync(GetStatementRequest getStatementRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {
                if (getStatementRequest != null)
                {
                    //save data to DB
                    mainResponse = await _GetStatementRepo.GetFullStatementAsync(getStatementRequest);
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
                string strRequest = JsonConvert.SerializeObject(getStatementRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Statement",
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
        /// Statement 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GETEmailFullStatement")]
        private async Task<MainResponse> GETEmailFullStatement(EmailFullStatementRequest getStatementRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {
                if (getStatementRequest != null)
                {
                    //save data to DB
                    mainResponse = await _GetStatementRepo.GetEmailStatementAsync(getStatementRequest);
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
                string strRequest = JsonConvert.SerializeObject(getStatementRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Statement",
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
