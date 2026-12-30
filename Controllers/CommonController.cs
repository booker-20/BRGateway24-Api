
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

    public class CommonController : ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<CommonController> _logger;
        private readonly AppSettings _appSettings;
        private readonly IAccountRepo _accountRepo;


        public CommonController(ILogger<CommonController> logger, AppSettings appSettings, ICommonRepo commonRepo, IAccountRepo accountRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _accountRepo = accountRepo;
        }

        [HttpPost("GetBranchList")]
        public async Task<ExternalResponse> GetBranchList(GeneralCall accountdetailsmodel)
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
                    mainResponse = await _commonRepo.GetBranchList(accountdetailsmodel);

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
                    MethodName = "GetBranchList",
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
        /// <summary>
        /// Get Account details
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetCodes")]
        public async Task<MainResponse> GetCodeDetails(CodeDetails codeDetails)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (codeDetails != null)
                {
                    mainResponse = await _commonRepo.GetCodesAsync(codeDetails);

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
                string strRequest = JsonConvert.SerializeObject(codeDetails);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetCodes",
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
