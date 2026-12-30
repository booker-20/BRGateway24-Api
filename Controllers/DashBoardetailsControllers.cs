using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Client;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Customers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;


namespace BRGateway24.Controllers
{
    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class DashBoardetails :ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<DashBoardetails> _logger;
        private readonly AppSettings _appSettings;
        private readonly IGetDashBoardetailsRepo _getDashBoardetailsRepo;



        public DashBoardetails(ILogger<DashBoardetails> logger, AppSettings appSettings, ICommonRepo commonRepo, IGetDashBoardetailsRepo GetDashBoardetailsRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _getDashBoardetailsRepo = GetDashBoardetailsRepo;
        }


        /// <summary>
        /// Get DashBoardetails 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetDashBoardetails")]
        private async Task<MainResponse> GetDashBoardetails(GetDashBoardetailsRequest getDashBoardetailsRequest)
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

                if (getDashBoardetailsRequest != null)
                {
                    //save data to DB
                    mainResponse = await _getDashBoardetailsRepo.GetDashBoardetailAsync(getDashBoardetailsRequest);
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
                string strRequest = JsonConvert.SerializeObject(getDashBoardetailsRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "get DashBoardetails",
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
