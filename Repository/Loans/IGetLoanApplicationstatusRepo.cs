using BRGateway24.Models;

namespace BRGateway24.Repository.Loans
{
    public interface IGetLoanApplicationstatusRepo
    {
        public Task<MainResponse> GetLoanApplicationstatusAsync(LoanApplicationstatusRequest loanApplicationstatusRequest);
    }

  
}
