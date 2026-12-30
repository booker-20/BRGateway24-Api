
using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.AccountRepo;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;
using BRGateway24.Repository;

namespace BRGateway24.Controllers
{


    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]

    public class WelfareManagementController : ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<AccountController> _logger;
        private readonly AppSettings _appSettings;
        private readonly IWelfare _welfareRepo;


        public WelfareManagementController(ILogger<AccountController> logger, AppSettings appSettings, ICommonRepo commonRepo, IWelfare welfareRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _welfareRepo = welfareRepo;
        }


        /// <summary>
        /// Get Account details
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetWelfareApplication")]
        private async Task<MainResponse> GetWelfareApplication(WelfareManagementModel welfareManagementModel)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (welfareManagementModel != null)
                {
                    //save data to DB
                    mainResponse = await _welfareRepo.GetWelfareApplication(welfareManagementModel);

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
                string strRequest = JsonConvert.SerializeObject(welfareManagementModel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetWelfareApplication",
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
