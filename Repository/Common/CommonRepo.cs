using BRGateway24.DataAccess;
using BRGateway24.Helpers;
using BRGateway24.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using RestSharp;
using SwiftApi.Repository.Security;
using System.Data;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace BRGateway24.Repository.Common
{
    public class CommonRepo: ICommonRepo
    {
        private readonly AppSettings _appsettings;
        private string aUsername = string.Empty;
        private string aPassword = string.Empty;
        string strCode = string.Empty;
        string strStatus = string.Empty;
        string indented = string.Empty;
        public string _connString = string.Empty;
        private readonly ISystemSecurity _systemSecurity;
        

        public CommonRepo(AppSettings appSettings, ISystemSecurity systemSecurity)
        {
            _appsettings = appSettings;
            aUsername = _appsettings.aUsername;
            aPassword = _appsettings.aPassword;
            _systemSecurity = systemSecurity;

        }

        public MainResponse InvokeResponse()
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();                      

            response = new Response()
            {
                Status = "999",
                Message = "An Error has Occured"                
            };

            mainResponse = new MainResponse()
            {
                OurBranchID = "",
                resp = response
            };

            return mainResponse;
        }
        
        public ExternalMainResponse InvokeResponses()
        {
            ExternalMainResponse mainResponse = new ExternalMainResponse();
            /*Response response = new Response();

            response = new Response()
            {
                Status = "999",
                Message = "An Error has Occured"
            };*/

            mainResponse = new ExternalMainResponse()
            {

                Status = "999",
                Message = "An Error has Occured",
                //OutputJSON="[]"
            };

            return mainResponse;
        }
        public MainResponse InvokeResponse(string msg)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();

            response = new Response()
            {
                Status = "999",
                Message = msg                           
            };

            mainResponse = new MainResponse()
            {
                OurBranchID = "",
                resp = response
            };

            return mainResponse;
        }

        public MainResponse InvokeResponse(string msg,string code)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();

            response = new Response()
            {
                Message = msg,
                Status = code

            };

            mainResponse = new MainResponse()
            {
                OurBranchID = "",
                resp = response
            };

            return mainResponse;
        }

        public MainResponse WaitingMessageResponse()
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();

            mainResponse = new MainResponse()
            {
                OurBranchID = "",
                resp = response
            };

            response = new Response()
            {
                Status = "00",
                Message = "Request Received and is being processed"                
                
            };

            return mainResponse;
        }

        public async Task<MainResponse> OnBoardingCallback(string uri, OnBoardingCallBackRequest requestObj)
        {
            var settings = new JsonSerializerSettings()
            {
                ContractResolver = new OrderedContractResolver()
            };
            var sBody = JsonConvert.SerializeObject(requestObj, Formatting.Indented, settings);
            MainResponse responseObj = new MainResponse();

            try
            {
                var options = new RestClientOptions(uri)
                {
                    ThrowOnAnyError = true,
                    MaxTimeout = -1,
                    RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
                };

                var client = new RestClient(options);
                //client.Authenticator = new HttpBasicAuthenticator(aUsername, aPassword);
                var request = new RestRequest(uri, Method.Post);
                request.AddHeader("Content-Type", "application/json");
                request.AddBody(sBody, "application/json");
                RestResponse response = await client.ExecuteAsync(request);
                //JArray jArray = new JArray(JToken.Parse(response.Content));
                responseObj.resp.Message = Convert.ToString(response.Content); //Convert.ToString(jArray);
                
                //Serilog.Log.Information(uri, sBody, "Onboarding", Convert.ToString(response.Content), "");
                

                return responseObj;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name + ex.Message.ToString(), MethodBase.GetCurrentMethod().DeclaringType.Name, uri, requestObj.RequestID);
                responseObj.resp.Message = ex.Message.ToString();                
                return responseObj;
            }
        }

        public async Task<AuditResp> APIAuditLogAsync(APIAuditLogRequest request)
        {
            AuditResp mainresponse = new AuditResp();
            String DbDetails = _appsettings.DBType.ToString() + '_' + _appsettings.DBServerName.ToString() + '_' + _appsettings.DatabaseName.ToString();
            try
            {

                UserInfo userInfo = _appsettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appsettings.DBType, _appsettings.DBServerName, _appsettings.DatabaseName, _appsettings.BRUserName, _appsettings.BRUserPassword, "BRGateway24API");


                using (System.Data.SqlClient.SqlConnection sql = _systemSecurity.GetConnectionV2(_appsettings.DBType, _appsettings.DBConnectionPath))
                {
                  //  using (SqlConnection sql = new SqlConnection(_connString))
              //  {
                    using (System.Data.SqlClient. SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.AUDITLOG, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;
                        cmd.CommandTimeout = 600;
                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@MethodName", SqlDbType.NVarChar, 30);
                        param.Value = request.MethodName;
                        param = cmd.Parameters.Add("@Action", SqlDbType.VarChar, 30);
                        param.Value = request.Action;
                        param = cmd.Parameters.Add("@AuditID", SqlDbType.VarChar, 30);
                        param.Value = request.AuditID;
                        param = cmd.Parameters.Add("@DetailRecords", SqlDbType.Xml);
                        param.Value = request.DetailRecords;
                        param = cmd.Parameters.Add("@Request", SqlDbType.VarChar, 8000);
                        param.Value = request.Request;
                        param = cmd.Parameters.Add("@Response", SqlDbType.VarChar,8000);
                        param.Value = request.Response;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser + DbDetails;



                        Response resp = new Response();
                        InvokeResponse invokeResponse = new InvokeResponse();
                        //await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            //Log has been Saved
                            _systemSecurity.LogDetails(_appsettings.userInfo, request.MethodName, request.Request, request.Response, DbDetails);
                        }

                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message.ToString());
                return mainresponse;
            }
        }
        public async Task<ExternalMainResponse> GetBranchList(GeneralCall accountdetailsmodel)
        {
            ExternalMainResponse mainresponse = new ExternalMainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(accountdetailsmodel);
                UserInfo userInfo = _appsettings.userInfo;
                //  _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;
                using (System.Data.SqlClient.SqlConnection sql = _systemSecurity.GetConnectionV2(_appsettings.DBType, _appsettings.DBConnectionPath))
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(Constants.GETBRANCHLIST, sql))
                    {
                        System.Data.SqlClient.SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        //  param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        //  param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@RequestData", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;



                        //Response res = new Response();
                        //await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string json = reader.GetString(0);
                                mainresponse = JsonConvert.DeserializeObject<ExternalMainResponse>(json);
                                //Console.WriteLine(mainresponse.OutputJSON.ToString());
                            }


                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                mainresponse = new ExternalMainResponse() { Status = "999", Message = ex.Message };
                return mainresponse;
            }

        }


         
        public async Task<MainResponse> GetCodesAsync(CodeDetails codeDetails)
        {
            string Type = codeDetails.ID; //default to same

            MainResponse mainresponse = new MainResponse();
            try
            {
                Match sysMatch = Regex.Match(codeDetails.ID, "System");
                Match userMatch = Regex.Match(codeDetails.ID, "User");
                Match staticMatch = Regex.Match(codeDetails.ID, "Static");
                Match countryMatch = Regex.Match(codeDetails.ID, "Country");
                Match cityMatch = Regex.Match(codeDetails.ID, "City");
                Match employerMatch = Regex.Match(codeDetails.ID, "Employer");

                

                if (sysMatch.Success)
                {
                    Type = sysMatch.Groups[0].Value;
                    int index = Type.Length;
                    codeDetails.ID = codeDetails.ID.Substring(index);
                }

                if (userMatch.Success)
                {
                    Type = userMatch.Groups[0].Value;
                    int index = Type.Length;
                    codeDetails.ID = codeDetails.ID.Substring(index);
                }

                if (staticMatch.Success)
                {
                    Type = staticMatch.Groups[0].Value;
                    int index = Type.Length;
                    codeDetails.ID = codeDetails.ID.Substring(index);
                }

                if (countryMatch.Success)
                {
                    Type = countryMatch.Groups[0].Value;
                    int index = Type.Length;
                    codeDetails.ID = codeDetails.ID.Substring(index);
                }

                if (cityMatch.Success)
                {
                    Type = cityMatch.Groups[0].Value;
                    int index = Type.Length;
                    codeDetails.ID = codeDetails.ID.Substring(index);
                }

                if (employerMatch.Success)
                {
                    Type = employerMatch.Groups[0].Value;
                    int index = Type.Length;
                    codeDetails.ID = codeDetails.ID.Substring(index);
                }

                var clientSrch = new List<CodeDetails>
                {
                    codeDetails
                };

                string strRequest = JsonConvert.SerializeObject(clientSrch);

                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

                UserInfo userInfo = _appsettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appsettings.DBType, _appsettings.DBServerName, _appsettings.DatabaseName, _appsettings.BRUserName, _appsettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETCODES, sql))
                    {
                        SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@ID", SqlDbType.NVarChar, 100);
                        param.Value = codeDetails.ID;
                        param = cmd.Parameters.Add("@Type", SqlDbType.NVarChar,50);
                        param.Value = Type;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;



                        Response res = new Response();
                        await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                res = reader.ConvertToObject<Response>();
                            }

                            if (res.Status == "000" || res.Status == "999")
                            {
                                if (await reader.NextResultAsync())
                                {
                                    while (await reader.ReadAsync())
                                    {
                                        mainresponse = reader.ConvertToObject<MainResponse>();
                                    }
                                }
                            }

                            mainresponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = ""
                            };
                        }


                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                return mainresponse;
            }
        }

        
        private class OrderedContractResolver : DefaultContractResolver
        {
            protected override System.Collections.Generic.IList<JsonProperty> CreateProperties(System.Type type, MemberSerialization memberSerialization)
            {
                return base.CreateProperties(type, memberSerialization).OrderBy(p => p.PropertyName).ToList();
            }
        }       

    }
}
