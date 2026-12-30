using BRGateway24.Models;

namespace BRGateway24.Repository.Transactions
{
    public interface IMiniStatementRepo
    {
        public Task<MainResponse> GetMiniStatementAsync(MiniStatementRequest miniStatementRequest);
        // 
    }
}
