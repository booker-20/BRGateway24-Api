using BRGateway24.Models;

namespace BRGateway24.Repository.Loans
{
    public interface IGetLoanAppraisalDetailsRepo
    {
        public Task<MainResponse> GetLoanAppraisalDetailsAsync(LoanAppraisalDetailsRequest loanAppraisalDetailsRequest);

    }
}
