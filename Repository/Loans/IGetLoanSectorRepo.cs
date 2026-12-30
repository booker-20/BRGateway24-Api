using BRGateway24.Models;

namespace BRGateway24.Repository.Loans
{
    public interface IGetLoanSectorRepo
    {
        public Task<MainResponse> GetLoanSectorAsync(LoanSectorRequest loanSectorRequest);
        //
    }
}
