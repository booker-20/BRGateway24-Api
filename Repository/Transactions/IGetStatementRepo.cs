using BRGateway24.Models;

namespace BRGateway24.Repository.Transactions
{
    public interface IGetStatementRepo
    {
        //Get and send statement  via email
        public Task<MainResponse> GetStatementAsync(GetStatementRequest getStatementRequest);

        //send statement only via email
        public Task<MainResponse> GetEmailStatementAsync(EmailFullStatementRequest getStatementRequest);

        //only get statement 
        public Task<MainResponse> GetFullStatementAsync(GetStatementRequest getStatementRequest);
    }
}
