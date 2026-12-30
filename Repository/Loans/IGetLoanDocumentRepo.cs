using BRGateway24.Models;

namespace BRGateway24.Repository.Loans
{
    public interface IGetLoanDocumentRepo
    {
        public Task<MainResponse> GetLoanDocumentAsync(LoanDocumentRequest loanDocumentRequest);

    }
}
