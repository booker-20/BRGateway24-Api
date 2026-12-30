using Azure.Core;
using BRGateway24.DataAccess;
using BRGateway24.Helpers;
using BRGateway24.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SwiftApi.Repository.Security;
using System;
using System.Data;

namespace BRGateway24.Repository.DivRebatesRepo
{
    public class DivRebatesRepo : IDivRebatesRepo
    {
        private readonly AppSettings _appSettings;
        public string _connString = string.Empty;
        private readonly ISystemSecurity _systemSecurity;



        public DivRebatesRepo(AppSettings appSettings, ISystemSecurity systemSecurity)
        {
            _appSettings = appSettings;
            _systemSecurity = systemSecurity;
        }


 

        public async Task<MainResponse> GetCustomerDivRebateAsync(DivRebatesRequest divrebatesrequest)
        {
            MainResponse mainresponse = new MainResponse();
            try
            {
                string strOnBoardingRequest = JsonConvert.SerializeObject(divrebatesrequest);
                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.GETCUSTOMERDIVREBATES, sql))
                    {
                        SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, 200);
                        param.Value = strOnBoardingRequest;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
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
                            reader.NextResult();

                            if (res.Status == "000" || res.Status == "999")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainresponse = reader.ConvertToObject<MainResponse>();
                                }

                            }

                            mainresponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = "",
                                //strCode = "",
                                //UniqueKey = ""
                            };

                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<MainResponse> PostCustomerDivRebateAsync(List<object> metadata, List<object> data)
        //public async Task<MainResponse> PostCustomerDivRebateAsync(DivRebatesPost divrebatesPost)
        {
            MainResponse mainresponse = new MainResponse();
            try
            {
                // Cast to dynamic
                dynamic item = data[0];
                string clientID = item.ClientID;
                string year = item.Year;
                string UniqueTRXID = item.UniqueTRXID;
                string TrxSource = item.TrxSource;

                //remove outer json array start
                string strdata = JsonConvert.SerializeObject(metadata);
                JArray outerArray = JArray.Parse(strdata);
                JArray innerArray = (JArray)outerArray[0];
                //remove outer json array end


                string strpostdata = JsonConvert.SerializeObject(innerArray);


                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.POSTCUSTOMERDIVREBATES, sql))
                    {
                        SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@Datetime", SqlDbType.DateTime);
                        param.Value = currentDateTime;
                        param = cmd.Parameters.Add("@OperatorID", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;
                        param = cmd.Parameters.Add("@ClientID", SqlDbType.NVarChar, 20);
                        param.Value = clientID;
                        param = cmd.Parameters.Add("@Year", SqlDbType.NVarChar, 20);
                        param.Value = year;
                        param = cmd.Parameters.Add("@UniqueTRXID", SqlDbType.NVarChar, 20);
                        param.Value = UniqueTRXID;
                        param = cmd.Parameters.Add("@TrxSource", SqlDbType.NVarChar, 20);
                        param.Value = TrxSource;

                        param = cmd.Parameters.Add("@DataJSON", SqlDbType.NVarChar, 10000);
                        param.Value = strpostdata;





                        Response res = new Response();
                        await sql.OpenAsync();

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                res = reader.ConvertToObject<Response>();
                            }
                            reader.NextResult();

                            if (res.Status == "000" || res.Status == "999")
                            {
                                while (await reader.ReadAsync())
                                {
                                    mainresponse = reader.ConvertToObject<MainResponse>();
                                }

                            }

                            mainresponse = new MainResponse()
                            {
                                resp = res,
                                OurBranchID = "",
                                //strCode = "",
                                //UniqueKey = ""
                            };

                        }
                    }
                }
                return mainresponse;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



    }
}
