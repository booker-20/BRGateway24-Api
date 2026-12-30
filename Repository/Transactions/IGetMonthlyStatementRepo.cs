using BRGateway24.Models;

namespace BRGateway24.Repository.Transactions
{
    public interface IGetMonthlyStatementRepo
    {
        public Task<MainResponse> GetMonthlyStatementAsync(MonthlyStatementRequest monthlyStatementRequest);
    }
}
