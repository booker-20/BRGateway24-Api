using Microsoft.AspNetCore.Mvc;
using BRGateway24.Repository.Loans;
using BRGateway24.Helpers;
using BRGateway24.Models;
using Newtonsoft.Json;
using System.Reflection;
using BRGateway24.Repository.Common;

namespace BRGateway24.Controllers
{
    [TypeFilter(typeof(ValidateRequest))]
    [ApiController]
    [Route("[controller]")]
    public class LoanCalculatorController : ControllerBase
    {
        private readonly ICommonRepo _commonRepo;
        private readonly ILogger<ClientController> _logger;
        private readonly AppSettings _appSettings;

        private readonly ILoanCalculatorRepo _loanCalculatorRepo;


        public LoanCalculatorController(ILoanCalculatorRepo loanCalculatorRepo, ICommonRepo commonRepo,AppSettings appSettings, ILogger<ClientController> logger)
        {
            _loanCalculatorRepo = loanCalculatorRepo;
            _commonRepo = commonRepo;
            _appSettings = appSettings;
            _logger = logger;

        }


        [HttpPost("CalculateLoan")]
        private async Task<MainResponse> CalculateLoan(LoanCalculationRequest loanCalculationRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();

            try
            {

                if (loanCalculationRequest != null)
                {
                    //save data to DB
                    mainResponse = await _loanCalculatorRepo.GetLoanCalculationAsync(loanCalculationRequest);
                    if (mainResponse is not null)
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
                string strRequest = JsonConvert.SerializeObject(loanCalculationRequest);
                string strResponse = JsonConvert.SerializeObject(mainResponse);
                string auditID = Guid.NewGuid().ToString();
                APIAuditLogRequest reqAudit = new APIAuditLogRequest()
                {
                    Action = "POST",
                    AuditID = auditID,
                    DetailRecords = "",
                    MethodName = "Loan Calculator",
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

        //==== minicalculation

        [HttpPost("MiniLoanCalculation")]
        private async Task<MainResponse> MiniLoanCalculation(MiniLoanCalculationRequest miniLoanCalculationRequest)
        {
            MainResponse mainResponse = new MainResponse();
            Response response = new Response();
            UserInfo userInfo = new UserInfo();


            string OurBranchID = string.Empty;


            try
            {

                if (miniLoanCalculationRequest != null)
                {
                    //save data to DB
                    mainResponse = await _loanCalculatorRepo.GetMiniLoanCalculationAsync(miniLoanCalculationRequest);
                    if (mainResponse is not null)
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
                string strRequest = JsonConvert.SerializeObject(miniLoanCalculationRequest);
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
    }
}
