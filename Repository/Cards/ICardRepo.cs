using BRGateway24.Models;

namespace BRGateway24.Repository.Cards
{
    public interface ICardRepo
    {
        public Task<MainResponse> BlockCardAsync(CardBlockingRequest cardBlockingrequest);

        public Task<MainResponse> AddCardAsync(AddCardRequest cardaddrequest);

        public Task<MainResponse> UnBlockCarAsync(CardUnBlockingRequest cardunblockingrequest);
    }
}
