using BRGateway24.DataAccess;
using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Customers;
using BRGateway24.Repository.Swift;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;


namespace BRGateway24.Controllers
{

    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]


    public class SwiftController
    {

        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<SwiftController> _logger;

        private readonly AppSettings _appSettings;
        private readonly IswiftRepo _swiftRepo;
        private string _countryClode = string.Empty;

        public SwiftController(ILogger<SwiftController> logger, AppSettings appSettings, ICommonRepo commonRepo, IswiftRepo swiftRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _swiftRepo = swiftRepo;

            _countryClode = _appSettings.CountryCode;
        }
        /// <summary>
        /// Client Onboarding
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddEditSwiftOutgoingIB")]
        private async Task<MainResponse> AddEditSwiftOutgoingIB(SwiftOutgoingRequest swiftoutgoingRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

        
            string OurBranchID = string.Empty;

        

            try
            {

                if (swiftoutgoingRequest != null)
                {
                    //save data to DB
                    mainResponse = await _swiftRepo.AddEditSwiftOutgoingIBAsync(swiftoutgoingRequest);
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
                }
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();


                }


                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(swiftoutgoingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddEditSwiftOutgoingIB",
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
