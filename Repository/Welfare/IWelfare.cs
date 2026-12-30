using BRGateway24.Models;

namespace BRGateway24.Repository
{
    public interface IWelfare
    {
        public Task<MainResponse> GetWelfareApplication(WelfareManagementModel welfareManagementModel);
        
    }
}