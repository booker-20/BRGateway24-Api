using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Cards;
using BRGateway24.Repository.Client;
using BRGateway24.Repository.Common;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;

namespace BRGateway24.Controllers
{

   // [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class CardManagementController : Controller
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<CardManagementController> _logger;
        private readonly AppSettings _appSettings;
        private readonly ICardRepo _cardsRepo;



        public CardManagementController(ILogger<CardManagementController> logger, AppSettings appSettings, ICommonRepo commonRepo, ICardRepo cardRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _cardsRepo = cardRepo;
        }



        /// <summary>
        /// Add a  Card  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddCard")]
        private async Task<MainResponse> AddCard(AddCardRequest cardaddrequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;



            try
            {

                if (cardaddrequest != null)
                {
                    //save data to DB
                    mainResponse = await _cardsRepo.AddCardAsync(cardaddrequest);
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
                string strRequest = JsonConvert.SerializeObject(cardaddrequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddCard",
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
        /// Block a  Card  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("CardBlocking")]
        private async Task<MainResponse> CardBlocking(CardBlockingRequest cardblockingrequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

         

            try
            {

                if (cardblockingrequest != null)
                {
                    //save data to DB
                    mainResponse = await _cardsRepo.BlockCardAsync(cardblockingrequest);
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
                string strRequest = JsonConvert.SerializeObject(cardblockingrequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "CardBlocking",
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
        ///UnBlock a Card
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("CardUnblocking")]
        private async Task<MainResponse> CardUnblocking(CardUnBlockingRequest cardunblockingrequest)
        {

            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();
            string OurBranchID = string.Empty;

            try
            {

                if (cardunblockingrequest != null)
                {
                    //save data to DB
                    mainResponse = await _cardsRepo.UnBlockCarAsync(cardunblockingrequest);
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
                return mainResponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
            }

            return mainResponse;
        }





    }
}

