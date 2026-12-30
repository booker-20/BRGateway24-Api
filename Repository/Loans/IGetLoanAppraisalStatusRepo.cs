using BRGateway24.Models;

namespace BRGateway24.Repository.Loans
{
    public interface IGetLoanAppraisalStatusRepo
    {
        public Task<MainResponse> GetLoanAppraisalStatusAsync(LoanAppraisalStatusRequest loanAppraisalStatusRequest);

    }
}
