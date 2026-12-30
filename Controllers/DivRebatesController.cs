using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.DivRebatesRepo;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;

namespace BRGateway24.Controllers
{


    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]

    public class DivRebatesController : ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<DivRebatesController> _logger;
        private readonly AppSettings _appSettings;
        private readonly IDivRebatesRepo _divRebatesRepo;


        public DivRebatesController(ILogger<DivRebatesController> logger, AppSettings appSettings, ICommonRepo commonRepo, IDivRebatesRepo divRebatesRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _divRebatesRepo = divRebatesRepo;
        }

        /// <summary>
        /// Get customer divideds
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetCustomerDivRebates")]
        private async Task<MainResponse> GetCustomerDivRebates(DivRebatesRequest divRebatesRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();
            string OurBranchID = string.Empty;



            try
            {

                if (divRebatesRequest != null)
                {
                    //save data to DB
                    mainResponse = await _divRebatesRepo.GetCustomerDivRebateAsync(divRebatesRequest);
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

                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(divRebatesRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetCustomerDivRebates",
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
        /// post customer divideds
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("PostCustomerDivRebates")]
        private async Task<MainResponse> PostCustomerDivRebates([FromBody] DivRebatesPost inputPayload)
        {

            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();
            string OurBranchID = string.Empty;

            try
            {

                if (inputPayload != null)
                {

                    var metadata = new List<object>();
                    var data = new List<object>();
                    data.Add(inputPayload.divrebatespostdata);
                    metadata.Add(inputPayload.divrebatespostmetadata);

                    mainResponse = await _divRebatesRepo.PostCustomerDivRebateAsync(metadata, data);

                    if (mainResponse == null)
                    {
                        mainResponse = new MainResponse()
                        {
                            resp = new Response()
                            {
                                Status = "999"
                            }
                        };
                    }

                    return mainResponse;
                }

            }
            //}

            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }

            return mainResponse;
        }






    }
}
