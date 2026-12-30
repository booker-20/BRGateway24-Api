using BRGateway24.Models;
using System.Threading.Tasks;

namespace BRGateway24.Repository.Cheque
{
    public interface IChequeRepo
    {
        public Task<MainResponse> RequestChequeBookAsync(ChequeBookRequest ChequeBookRequest);

        public Task<MainResponse> RequestgetBranchAsync(GetBranch getBranch);

        public Task<MainResponse> StopChequePaymentAsync(StopChequePayment StopChequePayment);

        public Task<MainResponse> NotifyLostChequeAsync(NotifyLostCheque NotifyLostCheque);

        public Task<MainResponse> GetChequeStatusAsync(GetChequeStatus GetChequeStatus);
    }
}
