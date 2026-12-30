using BRGateway24.Models;

namespace BRGateway24.Repository.Client
{
    public interface IGetDashBoardetailsRepo
    {
        public Task<MainResponse> GetDashBoardetailAsync(GetDashBoardetailsRequest getDashBoardetailsRequest);
    }
}
