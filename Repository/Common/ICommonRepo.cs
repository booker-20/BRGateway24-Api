using BRGateway24.Models;

namespace BRGateway24.Repository.Common
{
    public interface ICommonRepo
    {
        
        public Task<MainResponse> OnBoardingCallback(string uri, OnBoardingCallBackRequest requestObj);
        public Task<AuditResp> APIAuditLogAsync(APIAuditLogRequest request);      
        public ExternalMainResponse InvokeResponses();
        public MainResponse InvokeResponse();
        public MainResponse InvokeResponse(string msg);
        public MainResponse InvokeResponse(string msg,string code);
        public MainResponse WaitingMessageResponse();
        public Task<ExternalMainResponse> GetBranchList(GeneralCall accountdetailsmodel);

        public Task<MainResponse> GetCodesAsync(CodeDetails codeDetails);
    }
}
