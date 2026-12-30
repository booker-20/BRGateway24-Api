using BRGateway24.Models;

namespace BRGateway24.Repository.Deposits
{
    public interface IDepositsRepo
    {
        public Task<MainResponse> AddFDAccountAsync(AddFDAccountRequest addFDAccountRequest);
        public Task<MainResponse> GetFDAccountsAsync(GetFDAccountsRequest getFDAccountsRequest);
        public Task<MainResponse> StopFDAccountsAsync(StopFDAccountsRequest StopFDAccountsRequest);
        public Task<MainResponse> FDCalculatorAsync(FDCalculator fdCalculator);
        

        public Task<MainResponse> GoalBasedSavingAsync(GoalBasedSavingRequest goalBasedSavingRequest);

    }
}
