using BRGateway24.Models;

namespace BRGateway24.Repository.Loans
{
    public interface IGetLoanScheduleRepo
    {
        public Task<MainResponse> GetLoanScheduleAsync(LoanScheduleRequest loanScheduleRequest);
    }
}
