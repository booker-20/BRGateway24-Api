using BRGateway24.Helpers;
using BRGateway24.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using SwiftApi.Repository.Security;
using System.Data;
using BRGateway24.DataAccess;
using Newtonsoft.Json.Linq;
using Microsoft.Identity.Client;
using System;

namespace BRGateway24.Repository.Cards
{
    public class CardsRepo : ICardRepo
    {
        private readonly AppSettings _appSettings;
        public string _connString = string.Empty;
        private readonly ISystemSecurity _systemSecurity;

        public CardsRepo(AppSettings appSettings, ISystemSecurity systemSecurity)
        {
            _appSettings = appSettings;
            _systemSecurity = systemSecurity;
        }
        public async Task<MainResponse> AddCardAsync(AddCardRequest cardaddrequest)
        {
            MainResponse mainresponse = new MainResponse();

            string AccountID = null;
            string CardID = null;
            string ActionID = null;
            string Remarks = null;
            try
            {
                string strcardAddrequest = JsonConvert.SerializeObject(cardaddrequest);

                JObject jsonObject = JObject.Parse(strcardAddrequest);


                foreach (var value in jsonObject.Values())
                {
                    AccountID = jsonObject["AccountID"].ToString();
                  //  CardID = jsonObject["CardID"].ToString();
                    //ActionID = jsonObject["ActionID"].ToString();
                    Remarks = jsonObject["Remarks"].ToString();
                }





                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.ADDCARD, sql))
                    {
                        SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@OurBranchID", SqlDbType.NVarChar, 15);
                        param.Value = userInfo.strBranch;
                        param = cmd.Parameters.Add("@AccountID", SqlDbType.NVarChar, 20);
                        param.Value = AccountID;        
                        param = cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 20);
                        param.Value = Remarks;
                        param = cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 20);
                        param.Value = userInfo.strUser;
                        param = cmd.Parameters.Add("@CreatedOn", SqlDbType.DateTime);
                        param.Value = currentDateTime;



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
                                OurBranchID = ""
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

        public async Task<MainResponse> BlockCardAsync(CardBlockingRequest cardBlockingrequest)
        {
            MainResponse mainresponse = new MainResponse();
            string AccountID = null;
            string CardID = null;
            try
            {
                string strcardblockrequest = JsonConvert.SerializeObject(cardBlockingrequest);


                JObject jsonObject = JObject.Parse(strcardblockrequest);


                foreach (var value in jsonObject.Values())
                {
                    AccountID = jsonObject["AccountID"].ToString();
                    CardID = jsonObject["CardID"].ToString();

                }


                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.BLOCKCARD, sql))
                    {
                        SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@CardID", SqlDbType.NVarChar, 15);
                        param.Value = CardID;
                        param = cmd.Parameters.Add("@AccountID", SqlDbType.NVarChar, 200);
                        param.Value = AccountID;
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
                                OurBranchID = ""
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


        public async Task<MainResponse> UnBlockCarAsync(CardUnBlockingRequest cardunblockingrequest)
        {
            MainResponse mainresponse = new MainResponse();
            string AccountID = null;
            string CardID = null;
            try
            {
                string strcardunblockrequest = JsonConvert.SerializeObject(cardunblockingrequest);
                JObject jsonObject = JObject.Parse(strcardunblockrequest);


                foreach (var value in jsonObject.Values())
                {
                    AccountID = jsonObject["AccountID"].ToString();
                    CardID = jsonObject["CardID"].ToString();

                }


                UserInfo userInfo = _appSettings.userInfo;
                _connString = _systemSecurity.GetConnectionString(_appSettings.DBType, _appSettings.DBServerName, _appSettings.DatabaseName, _appSettings.BRUserName, _appSettings.BRUserPassword, "BRGateway24API");
                DateTime currentDateTime = DateTime.Now;

                using (SqlConnection sql = new SqlConnection(_connString))
                {
                    using (SqlCommand cmd = new SqlCommand(Constants.UNBLOCKCARD, sql))
                    {
                        SqlParameter param;

                        cmd.CommandType = CommandType.StoredProcedure;
                        param = cmd.Parameters.Add("@CardID", SqlDbType.NVarChar, 15);
                        param.Value = CardID;
                        param = cmd.Parameters.Add("@AccountID", SqlDbType.NVarChar, 200);
                        param.Value = AccountID;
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
                                OurBranchID = ""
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
