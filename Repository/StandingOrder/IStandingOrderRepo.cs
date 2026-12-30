using BRGateway24.Models;

namespace BRGateway24.Repository.StandingOrder
{
    public interface IStandingOrderRepo
    {
        public Task<MainResponse> MaintainStandingOrderAsync(StandingOrderRequest standingOrderRequest);

        public Task<MainResponse> GetClientStandingOrderAsync(ClientStandingOrders clientStandingOrders);

        public Task<MainResponse> StopStandingOrderAsync(StopStandingOrder StopStandingOrder);
         
        public Task<MainResponse> InternalStandingOrderAsync(StandingOrderRequest standingOrderRequest);

       
    }

}
