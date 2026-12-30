using BRGateway24.Models;

namespace BRGateway24.Repository.AccountRepo
{
    public interface IAccountRepo
    {
        public Task<ExternalMainResponse> GetAccountBalanceAsync(AccountBalanceModel accountbalmodel);
        public Task<ExternalMainResponse> GetQuatamAccountBalanceAsync(AccountVerificationDetails accountbalmodel);
        

        // public Task<ExternalMainResponse> GetKYCFromAccount(AccountVerificationDetails accountbalmodel);
        public Task<ExternalMainResponse> GetKYCFromAccountAsync(AccountVerificationDetails accountbalmodel);
        public Task<ExternalMainResponse> GetClientLoanHistory(AccountVerificationDetails accountbalmodel);
        public Task<ExternalMainResponse> GetAccountTransactionHistory(AccountTransactionHistory accountdetailsmodel);


        public Task<ExternalMainResponse> GetAccountDetailsAsync(AccountDetailsModel accountdetailsmodel);
        public Task<ExternalMainResponse> GetAccountVerificationDetailsAsync(AccountVerificationDetails accountdetailsmodel);
        public Task<ExternalMainResponse> GetAccountsList(AccountVerificationDetails accountdetailsmodel);

        
        public Task<MainResponse> GetAccountSignatoriesAsync(AccountSignatories accountSignatories);

        
    }
}