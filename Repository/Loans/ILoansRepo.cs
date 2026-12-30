using BRGateway24.Models;

namespace BRGateway24.Repository.Loans
{
    public interface ILoansRepo
    {
       
        public Task<MainResponse> GetCustomerLoansQueryAsync(CustomerLoansQuery customerloansquery);
        public Task<MainResponse> LoanSendRequestCodeAsync(LoanRequestCode loanrequestcode);
        public Task<MainResponse> LoanVerifyRequestAsync(LoanVerifyRequestCode loanverifyrequestcode);
        public Task<MainResponse> loanRefinanceAsync(LoanRefinance loanrefinance);
        public Task<MainResponse> LoanApplicationAsync(LoanApplicationRequest loanApplicationRequest);
        public Task<MainResponse> LoanRepaymentAsync(LoanRepaymentRequest loanRepaymentRequest);
        public Task<MainResponse> LoanBalanceAsync(LoanBalanceRequest loanBalanceRequest);
        public Task<MainResponse> LoanDetailsAsync(LoanDetailsRequest loanDetailsRequest);        
        public Task<MainResponse> GetClientLoansHistoryAsync(CLientBasedOnAccountRequest loanDetailsRequest);
        public Task<MainResponse> LoanOnPhonePaymentAsync(LoanOnPhonePaymentRequest loanOnPhonePaymentRequest);
        public Task<MainResponse> LoanOnPhoneRequestAsync(LoanOnPhoneRequest loanOnPhoneRequest);
        public Task<MainResponse> WFLoanApplicationAsync(WFLoanApplicationRequest wFLoanApplicationRequest);
        public Task<MainResponse> RejectLoanApplicationAsync(RejectLoanApplicationRequest rejectLoanApplicationRequest);

        public Task<MainResponse> LoanEmploymentDetailsAsync(LoanEmployementDetailsRequest loanEmploymentdetailsrequest);

        public Task<MainResponse> GetWFLoanGuarantorsAsync(GetWFLoanGuarantorsRequest getWFLoanGuarantorsRequest);

        public Task<MainResponse> GetWFLoanGuaranteedAsync(GetWFLoanGuaranteedRequest getWFLoanGuaranteedRequest);

        public Task<MainResponse> GetGuarantorEligibilityAsync(GetGuarantorEligibilityRequest getGuarantorEligibilityRequest);

        public Task<MainResponse> LoanOnPhoneBalanceAsync(LoanOnPhoneBalance LoanOnPhoneBalance);

        public Task<MainResponse> LoanOnPhoneLimitAsync(LoanOnPhoneLimit LoanOnPhoneLimit);

        public Task<MainResponse> MaintainLoanDocumentsAsync(MaintainLoanDocumentsRequest maintainLoanDocumentsRequest);
        public Task<MainResponse> GetLoanBoardCommitteeAsync();
        public Task<MainResponse> MaintainGuarantorsAsync(MaintainGuarantorsRequest maintainGuarantorsRequest);
        public Task<MainResponse> ConsolidatedLoansAsync(ConsolidatedLoans consolidatedLoans);
        

    }
}
