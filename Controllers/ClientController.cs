using BRGateway24.DataAccess;
using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Customers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;
using System.IO;
using System;

namespace BRGateway24.Controllers
{

    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<ClientController> _logger;
        private readonly AppSettings _appSettings;
        private readonly IClientRepo _clientRepo;
        private string _countryClode = string.Empty;
        static string imgHost = string.Empty;


        public ClientController(ILogger<ClientController> logger, AppSettings appSettings, ICommonRepo commonRepo, IClientRepo clientRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _clientRepo = clientRepo;

            _countryClode = _appSettings.CountryCode;
            imgHost = _appSettings.ImageProxyURL;
        }
        /// <summary>
        /// Client Onboarding
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("ClientOnboarding")]
        private async Task<MainResponse> ClientOnboarding(OnBoardingRequest onBoardingRequest)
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

                if (onBoardingRequest != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.ClientOnboardingAsync(onBoardingRequest);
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
                string strRequest = JsonConvert.SerializeObject(onBoardingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Client Onboarding",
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
        /// Add Group Member
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddGroupMember")]
        private async Task<MainResponse> AddGroupMember(GroupOnBoardingRequest groupOnBoardingRequest)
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

                if (groupOnBoardingRequest != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.GroupOnboardingAsync(groupOnBoardingRequest);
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
                string strRequest = JsonConvert.SerializeObject(groupOnBoardingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Add  GroupMember",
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
        /// Add Corprate Member
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddCorprateMember")]
        private async Task<MainResponse> AddCorprateMember(CorprateOnBoardingRequest corprateOnBoardingRequest)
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

                if (corprateOnBoardingRequest != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.CorprateOnboardingAsync(corprateOnBoardingRequest);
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
                string strRequest = JsonConvert.SerializeObject(corprateOnBoardingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Add  GroupMember",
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
        ///Add Joint Member
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddJointMember")]
        private async Task<MainResponse> AddJointMember(JointMemberOnBoardingRequest jointMemberOnBoardingRequest)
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

                if (jointMemberOnBoardingRequest != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.JointOnboardingAsync(jointMemberOnBoardingRequest);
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
                string strRequest = JsonConvert.SerializeObject(jointMemberOnBoardingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Add  GroupMember",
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
            /// Client Images
            /// </summary>
            /// <param name="request"></param>
            /// <returns></returns>
            [HttpPost("ClientImages")]
            private async Task<MainResponse> ClientImages(PhotoAndSign photoAndSignature)
            {
                MainResponse mainResponse = new MainResponse();
                Response response = new Response();
                UserInfo userInfo = new UserInfo();

                string OurBranchID = string.Empty;
                try
                {

                    if (photoAndSignature != null)
                    {
                        //var requestData = photoAndSignature; // JsonConvert.DeserializeObject<PhotoAndSign>(payload);                    
                        //foreach (var photo in requestData.photoAndSignature)
                        //{
                        //    if (!string.IsNullOrEmpty(photo.Image))
                        //    {
                        //        photo.Image = await ManageImageAddAsync(photo.Image, photo.ClientID);
                        //    }
                        //}

                        mainResponse = await _clientRepo.ClientImagesAsync(photoAndSignature);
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
                    string strRequest = JsonConvert.SerializeObject(photoAndSignature);
                    string strResponse = JsonConvert.SerializeObject(mainResponse);
                    string auditID = Guid.NewGuid().ToString();
                    APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                    {
                        Action = "POST",
                        AuditID = auditID,
                        DetailRecords = "",
                        MethodName = "ClientImages",
                        Request = strRequest,
                        Response = strResponse
                    };

                    await _commonRepo.APIAuditLogAsync(reqAudit);
                    ////////////////////Log these details end ////////////////



                }
                catch (Exception ex)
                {
                    mainResponse = new MainResponse
                    {
                        OurBranchID = "",
                        resp = new Response
                        {
                            Message = "failed",
                            Status = "999",
                            OutputJSON = "{}"
                        }
                    };
                    Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
                }

                return mainResponse;

            }

        //public static async Task<string> ManageImageAddAsync(string strImage, string imageName )
        //{
        //    //var jsonObject = JsonConvert.DeserializeObject<JObject>(strImage);
        //    //var details = jsonObject["Details"][0];
        //    //var photoSignatureArray = JArray.Parse(details["PhotoSignature"].ToString());
        //    ApiService apiService = new ApiService();
        //   // string strPhoto = await apiService.EncInImageAsync(strImage, imgHost + "/api/Values/ImageEIn");
        //    ////string strSign = await apiService.DecOutImageAsync(photoSignatureArray[0]["Signature"].ToString(), "http://localhost:23087/api/Values/ImageDOut");
        //    //photoSignatureArray[0]["Photo"] = strPhoto;
        //    ////photoSignatureArray[0]["Signature"] = strSign;
        //    //details["PhotoSignature"] = photoSignatureArray.ToString(Formatting.None);
        //    //string updatedJsonString = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);
           
        //    byte[] imageBytes = Convert.FromBase64String(strImage);

        //    string strPhoto1 = await apiService.EncInImageAsync(strImage, imageName);

        //    return strPhoto1;
        //}
      

        //public async Task<MainResponse> ClientImages(PhotoAndSign photoAndSignature)
        //{
        //    MainResponse mainResponse = new MainResponse();
        //    Response response = new Response();
        //    UserInfo userInfo = new UserInfo();

        //    string OurBranchID = string.Empty;
        //    try
        //    {

        //        if (photoAndSignature != null)
        //        {
        //            //save data to DB
        //            mainResponse = await _clientRepo.ClientImagesAsync(photoAndSignature);
        //            if (mainResponse == null)
        //            {
        //                mainResponse = new MainResponse()
        //                {
        //                    resp = new Response()
        //                    {
        //                        Status = "999"
        //                    }
        //                };
        //            }
        //        }
        //        else
        //        {
        //            mainResponse = _commonRepo.InvokeResponse();


        //        }

        ////////////////////Log these details start ////////////////
        //string strRequest = JsonConvert.SerializeObject(photoAndSignature);
        //string strResponse = JsonConvert.SerializeObject(mainResponse);
        //string auditID = Guid.NewGuid().ToString();
        //APIAuditLogRequest reqAudit = new APIAuditLogRequest()
        //{
        //    Action = "POST",
        //    AuditID = auditID,
        //    DetailRecords = "",
        //    MethodName = "ClientImages",
        //    Request = strRequest,
        //            Response = strResponse
        //        };

        //        await _commonRepo.APIAuditLogAsync(reqAudit);
        //        ////////////////////Log these details end ////////////////



        //    }
        //    catch (Exception ex)
        //    {
        //        Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
        //    }

        //    return mainResponse;

        //}

        /// <summary>
        /// Client Documents
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("ClientDocuments")]
        private async Task<MainResponse> ClientDocs(Documents document)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;
            try
            {

                if (document != null)
                {
                    mainResponse = await _clientRepo.ClientDocsAsync(document);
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
                string strRequest = JsonConvert.SerializeObject(document);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Clientdocuments",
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
        /// Check if client Exists
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("SearchClient")]
        private async Task<MainResponse> GetClientAsync(ClientSearch clientSearch)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            if (clientSearch.MobileNo != "string" && clientSearch.MobileNo != string.Empty)
            {
                clientSearch.MobileNo = Constants.FormatMobile(clientSearch.MobileNo, _countryClode);
            }

            string OurBranchID = string.Empty;

            try
            {

                if (clientSearch != null)
                {
                    mainResponse = await _clientRepo.GetClientAsync(clientSearch);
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
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();


                }


                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(clientSearch);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Client Search",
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
        /// Client relation Onboarding
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("ClientRelationOnboarding")]
        private async Task<MainResponse> ClientRelationOnboarding(ClientRelationNew ClientRelationNew)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //ClientRelationNew.MobileNo = Constants.FormatMobile(ClientRelationNew.MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (ClientRelationNew != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.clientRelationOnboardingAsync(ClientRelationNew);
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
                string strRequest = JsonConvert.SerializeObject(ClientRelationNew);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "ClientRelation Onboarding",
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
        /// GetClientByUniqueNumber
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetClientByUniqueNumber")]
        private async Task<MainResponse> GetClientByUniqueNumber(ClientByUniqueNumber ClientByUniqueNumber)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //ClientRelationNew.MobileNo = Constants.FormatMobile(ClientRelationNew.MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (ClientByUniqueNumber != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.GetClientByUniqueNumberAsync(ClientByUniqueNumber);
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
                string strRequest = JsonConvert.SerializeObject(ClientByUniqueNumber);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "ClientByUniqueNumber",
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


        //done by chee
        /// <summary>
        /// GetMemberExitDetails
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetMemberExitDetails")]
        private async Task<MainResponse> GetMemberExitDetails(GetMemberExitDetails getMemberExitDetails)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;


            try
            {
                if (getMemberExitDetails != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.GetMemberExitDetailsAsync(getMemberExitDetails);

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
                string strRequest = JsonConvert.SerializeObject(getMemberExitDetails);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetMemberExitDetails",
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
        //kdb
        /// <summary>
        /// GetClient 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetClientDetails")]
        private async Task<MainResponse> GetClientDetails(GetClientDetails GetClientDetails)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //GetClientDetails .MobileNo = Constants.FormatMobile(GetClientDetails .MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (GetClientDetails != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.GetClientDetailsAsync(GetClientDetails);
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
                string strRequest = JsonConvert.SerializeObject(GetClientDetails);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetClientDetails ",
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

        //kdb
        /// <summary>
        /// GetClientLnEligibility 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetClientLnEligibility")]
        private async Task<MainResponse> GetClientLnEligibility(GetClientLnEligibility GetClientLnEligibility)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //GetClientLnEligibility .MobileNo = Constants.FormatMobile(GetClientLnEligibility .MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (GetClientAccounts != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.GetClientLnEligibilityAsync(GetClientLnEligibility);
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
                string strRequest = JsonConvert.SerializeObject(GetClientLnEligibility);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetClientLnEligibility ",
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

        //kdb
        /// <summary>
        /// GetClientAccounts 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetClientAccounts")]
        private async Task<MainResponse> GetClientAccounts(GetClientAccounts GetClientAccounts)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //GetClientAccounts .MobileNo = Constants.FormatMobile(GetClientAccounts .MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (GetClientAccounts != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.GetClientAccountsAsync(GetClientAccounts);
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
                string strRequest = JsonConvert.SerializeObject(GetClientAccounts);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetClientAccounts ",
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
        /// Forgot Password 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("ForgotPassword")]
        private async Task<MainResponse> ForgotPassword(ForgotPasswordRequest forgotPasswordRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {

                if (GetClientAccounts != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.ForgotPasswordAsync(forgotPasswordRequest);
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
                string strRequest = JsonConvert.SerializeObject(GetClientAccounts);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "ForgotPassword ",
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
        /// Security Question 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost("GetSecurityQuestions")]
        private async Task<MainResponse> GetSecurityQuestion()
        {
            CodeDetails codeDetails = new CodeDetails()
            {
                ID = "UserSecurityQuestion"
            };

            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (codeDetails != null)
                {
                    //save data to DB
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


                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(codeDetails);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetSecurityQuestion ",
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


        //KDB
        /// <summary>
        /// AddMinor
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddMinor")]
        private async Task<MainResponse> AddMinor(MinorOnboarding MinorOnboarding)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //AddMinor.MobileNo = Constants.FormatMobile(AddMinor.MobileNo);
            string OurBranchID = string.Empty;


            try
            {

                if (AddMinor != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.AddMinorAsync(MinorOnboarding);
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
                string strRequest = JsonConvert.SerializeObject(MinorOnboarding);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddMinor",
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
        /// Add Employee
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddEmployee")]
        private async Task<MainResponse> AddEmployee(OnBoardingRequest onBoardingRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            //AddEmployee.MobileNo = Constants.FormatMobile(AddEmployee.MobileNo);
            string OurBranchID = string.Empty;

            //ExtraData extraData = new ExtraData()
            //{
            //    MobileNo = request.MobileNo,
            //    LegacyAccountID = request.Accountno
            //};

            try
            {

                if (AddMinor != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.AddEmployeeAsync(onBoardingRequest);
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
                string strRequest = JsonConvert.SerializeObject(onBoardingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddEmployee",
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
        /// Add Chama 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddChama")]
        private async Task<MainResponse> AddChama(AddChamaRequest AddChamaRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {

                    //save data to DB
                    mainResponse = await _clientRepo.AddChamaAsync(AddChamaRequest);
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
                
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();


                }


                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(AddChamaRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddChama",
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
        /// Add Non Resident Member
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddNonResidentMember")]
        private async Task<MainResponse> AddNonResidentMember(AddNonResidentMemberRequest addNonResidentMemberRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {

                    //save data to DB
                    mainResponse = await _clientRepo.AddNonResidentMemberAsync(addNonResidentMemberRequest);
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
                
                else
                {
                    mainResponse = _commonRepo.InvokeResponse();


                }


                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(addNonResidentMemberRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddNonResidentMember ",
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
        /// Add Individal Member 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddIndividalMember")]
        private async Task<MainResponse> AddIndividalMember(OnBoardingRequest onBoardingRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;



            try
            {

                if (onBoardingRequest != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.AddIndividalMemberAsync(onBoardingRequest);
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
                string strRequest = JsonConvert.SerializeObject(onBoardingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddIndividalMember",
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
        /// Add non Individal Member 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddNonIndividalMember")]
        private async Task<MainResponse> AddNonIndividalMember(OnBoardingRequest onBoardingRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;



            try
            {

                if (onBoardingRequest != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.AddNonIndividalMemberAsync(onBoardingRequest);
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
                string strRequest = JsonConvert.SerializeObject(onBoardingRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddIndividalMember",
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
        [HttpPost("DMSDocumentsVerification")]
        private async Task<MainResponse> DMSDocumentsVerification(DMSDocumentVerificationModel dMSDocumentModel)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            dMSDocumentModel.MobileNumber = Constants.FormatMobile(dMSDocumentModel.MobileNumber,_appSettings.CountryCode);
            string OurBranchID = string.Empty;

            try
            {

                if (dMSDocumentModel != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.DMSDocumentsVerificationAsync(dMSDocumentModel);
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
                string strRequest = JsonConvert.SerializeObject(dMSDocumentModel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "dMSDocumentModel",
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
        [HttpPost("DMSBoardApproval")]
        private async Task<MainResponse> DMSBoardApproval(DMSOnBoardApprovalModel dMSOnBoardApprovalModel)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            dMSOnBoardApprovalModel.MobileNumber = Constants.FormatMobile(dMSOnBoardApprovalModel.MobileNumber, _appSettings.CountryCode);
            string OurBranchID = string.Empty;

            try
            {

                if (dMSOnBoardApprovalModel != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.DMSBoardApprovalAsync(dMSOnBoardApprovalModel);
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
                string strRequest = JsonConvert.SerializeObject(dMSOnBoardApprovalModel);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "dMSOnBoardApprovalModel",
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
        /// Add Account Service
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("AddAccountService")]
        private async Task<MainResponse> AddAccountService(AddAccountServiceRequest addAccountServiceRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {

                //save data to DB
                mainResponse = await _clientRepo.AddAccountServiceAsync(addAccountServiceRequest);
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

                else
                {
                    mainResponse = _commonRepo.InvokeResponse();


                }


                ////////////////////Log these details start ////////////////
                string strRequest = JsonConvert.SerializeObject(addAccountServiceRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "AddAccountService",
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
        /// GetFaydaDetails
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetFaydaDetails")]
        private async Task<MainResponse> GetFaydaDetails(SignatoryDetails signatorydetails)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            string OurBranchID = string.Empty;

            try
            {

                if (signatorydetails != null)
                {
                    //save data to DB
                    mainResponse = await _clientRepo.GetSignatoryDetailsAsync(signatorydetails);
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
                string strRequest = JsonConvert.SerializeObject(signatorydetails);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetSignatoryDetails",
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
