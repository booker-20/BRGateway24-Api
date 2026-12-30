using BRGateway24.Models;

namespace BRGateway24.Repository.Swift
{
    public interface IswiftRepo
    {
        public Task<MainResponse> AddEditSwiftOutgoingIBAsync(SwiftOutgoingRequest swiftoutgoingRequest);
    }
}
