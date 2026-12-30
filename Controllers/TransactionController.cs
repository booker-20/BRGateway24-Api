using BRGateway24.Helpers;
using BRGateway24.Models;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Transactions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection;

namespace BRGateway24.Controllers
{
    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<TransactionController> _logger;
        private readonly AppSettings _appSettings;
        private readonly ITransactionsRepo _transactionRepo;

        public TransactionController(ILogger<TransactionController> logger, ICommonRepo commonRepo, AppSettings appSettings, ITransactionsRepo transactionRepo)
        {
            _logger = logger;
            _appSettings = appSettings;
            _commonRepo = commonRepo;
            _transactionRepo = transactionRepo;
        }


        [HttpPost("MultiTransferTransaction")]
        public async Task<ExternalResponse> MultiTransferTransaction(MultiTransaction accountdetailsmodel)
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
                    mainResponse = await _transactionRepo.MultiTransferTransaction(accountdetailsmodel);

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
                    MethodName = "MultiTransferTransaction",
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

            var outputType = mainResponse.OutputJSON?.GetType().FullName;
            var outputValue = JsonConvert.SerializeObject(mainResponse.OutputJSON);

            Console.WriteLine("Output Type: " + outputType);
            Console.WriteLine("Output Value: " + outputValue);

            ExternalResponse nn = new ExternalResponse()
            {
                Message = mainResponse.Message,
                OutputJSON = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
                        mainResponse.OutputJSON!.ToString()
                    ),// JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
                Status = mainResponse.Status,
                MessageID = mainResponse.MessageID

            };
            return nn;
        }
        //[HttpPost("ConfirmTransactionStatus")]
        //public async Task<ExternalResponse> ConfirmTransactionStatus(ConfirmTransaction accountdetailsmodel)
        //{
        //    ExternalMainResponse mainResponse = new ExternalMainResponse();

        //    Response response = new Response();
        //    UserInfo userInfo = new UserInfo();

        //    string OurBranchID = string.Empty;

        //    try
        //    {

        //        if (accountdetailsmodel != null)
        //        {
        //            //save data to DB
        //            mainResponse = await _transactionRepo.ConfirmTransactionStatus(accountdetailsmodel);

        //        }
        //        else
        //        {
        //            mainResponse = _commonRepo.InvokeResponses();
        //        }

        //        ////////////////////Log these details start ///////////////////
        //        string strRequest = JsonConvert.SerializeObject(accountdetailsmodel);
        //        string strResponse = JsonConvert.SerializeObject(mainResponse);
        //        string auditID = Guid.NewGuid().ToString();
        //        APIAuditLogRequest reqAudit = new APIAuditLogRequest()
        //        {
        //            Action = "POST",
        //            AuditID = auditID,
        //            DetailRecords = "",
        //            MethodName = "ConfirmTransaction",
        //            Request = strRequest,
        //            Response = strResponse
        //        };

        //        await _commonRepo.APIAuditLogAsync(reqAudit);
        //        ////////////////////Log these details end ////////////////

        //    }
        //    catch (Exception ex)
        //    {
        //        Serilog.Log.Error(ex, MethodBase.GetCurrentMethod().DeclaringType.Name, MethodBase.GetCurrentMethod().DeclaringType.Name, userInfo.strUser, userInfo.MachineIP);
        //    }



        //    ExternalResponse nn = new ExternalResponse()
        //    {
        //        Message = mainResponse.Message,
        //        OutputJSON = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
        //   mainResponse.OutputJSON!.ToString()
        //   ),//JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
        //        Status = mainResponse.Status,
        //        MessageID = mainResponse.MessageID

        //    };
        //    return nn;



        //}

        [HttpPost("SingleTransferTransaction")]
        public async Task<ExternalResponse> SingleTransferTransaction(SingleTransaction accountdetailsmodel)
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
                    mainResponse = await _transactionRepo.SingleTransferTransaction(accountdetailsmodel);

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
                    MethodName = "SingleTransferTransaction",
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
                    mainResponse.OutputJSON!.ToString()
                    ),//JsonConvert.SerializeObject(mainResponse.OutputJSON),//?.ToString() ?? "", 
                Status = mainResponse.Status,
                MessageID = mainResponse.MessageID

            };
            return nn;
        }
        /// <summary>
        /// Internal Transfer
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("IntenalTransfer")]
        public async Task<MainResponse> InternalTransfer(InternalTransferRequest internalTransferRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (internalTransferRequest is not null)
                {
                    mainResponse = await _transactionRepo.InternalTransferAsync(internalTransferRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(internalTransferRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Internal Transfer",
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
        /// Funds Transfer RTGS
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("FundsTransferRTGS")]
        private async Task<MainResponse> FundsTransferRTGS(FundsTransferRTGSRequest fundsTransferRTGSRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (fundsTransferRTGSRequest is not null)
                {
                    fundsTransferRTGSRequest.AuditID = Convert.ToString(Guid.NewGuid());
                    mainResponse = await _transactionRepo.FundsTransferRTGSAsync(fundsTransferRTGSRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(fundsTransferRTGSRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Funds Transfer RTGS",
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
        /// Transaction Reversal
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("TransactionReversal")]
        public async Task<MainResponse> TransactionReversal(TransactionReversalRequest transactionReversalRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (transactionReversalRequest is not null)
                {
                    mainResponse = await _transactionRepo.TransactionReversalAsync(transactionReversalRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(transactionReversalRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Transaction Reversal",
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
        /// Batch IB Transaction
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("BatchIbTrx")]
        private async Task<MainResponse> BatchIBTrx(BatchIBTrxRequest batchIbRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (batchIbRequest is not null)
                {
                    mainResponse = await _transactionRepo.BatchIBTrxAsync(batchIbRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(batchIbRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "BatchIbTrx",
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
        /// EFT Transfer 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("EFTTransfer")]
        private async Task<MainResponse> EFTTransfer(EFTTransferRequest eFTTransferRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (eFTTransferRequest is not null)
                {
                    mainResponse = await _transactionRepo.EFTTransferAsync(eFTTransferRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(eFTTransferRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "EFT Transfer",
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

        [HttpPost("AgentCardlessWithdrawal")]
        private async Task<MainResponse> AgentCardlessWithdrawal(AgentCardlessWithdrawal agentcardlessWithdrawal)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (AgentCardlessWithdrawal != null)
                {
                    mainResponse = await _transactionRepo.AgentCardlessWithdrawalAsync(agentcardlessWithdrawal);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(AgentCardlessWithdrawal);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Agent Cardless Withdrawal",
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



        [HttpPost("AgentCardlessWithdrawalValidate")]
        private async Task<MainResponse> AgentCardlessWithdrawalValidate(AgentCardlessWithdrawalValidate agentCardlessWithdrawalValidate)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (AgentCardlessWithdrawalValidate != null)
                {
                    mainResponse = await _transactionRepo.AgentCardlessWithdrawalValidateAsync(agentCardlessWithdrawalValidate);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(AgentCardlessWithdrawalValidate);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Agent Cardless Withdrawal",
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

        [HttpPost("CardlessWithdrawal")]
        private async Task<MainResponse> CardlessWithdrawal(CardlessWithdrawal cardlessWithdrawal)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (CardlessWithdrawal != null)
                {
                    mainResponse = await _transactionRepo.CardlessWithdrawalAsync(cardlessWithdrawal);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(CardlessWithdrawal);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Cardless Withdrawal",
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

        [HttpPost("CardlessWithdrawalReedem")]
        private async Task<MainResponse> CardlessWithdrawalReedem(CardlessWithdrawalReedem cardlessWithdrawal)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (CardlessWithdrawal != null)
                {
                    mainResponse = await _transactionRepo.CardlessWithdrawalReedemAsync(cardlessWithdrawal);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(CardlessWithdrawal);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Cardless Withdrawal Reedem",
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
        /// GetDailyExchangeRates 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetExchangeRates")]
        private async Task<MainResponse> GetExchangeRates(GetExchangeRatesRequest getExchangeRatesRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (getExchangeRatesRequest is not null)
                {
                    mainResponse = await _transactionRepo.GetExchangeRatesAsync(getExchangeRatesRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(getExchangeRatesRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetExchangeRates",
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
        /// GetTradefinance 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("GetTradefinance")]
        private async Task<MainResponse> GetTradefinance(GetTradeFinanceRequest getTradeFinanceRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {
                if (getTradeFinanceRequest is not null)
                {
                    mainResponse = await _transactionRepo.GetTradeFinanceRequestAsync(getTradeFinanceRequest);
                    if (mainResponse?.resp is not null)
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
                string strRequest = JsonConvert.SerializeObject(getTradeFinanceRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "GetExchangeRates",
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
