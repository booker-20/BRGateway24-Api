using BRGateway24.Models;

namespace BRGateway24.Repository.Transactions
{
    public interface ITransactionsRepo
    {
        public Task<ExternalMainResponse> MultiTransferTransaction(MultiTransaction internalTransferRequest);
        public Task<ExternalMainResponse> SingleTransferTransaction(SingleTransaction internalTransferRequest);

        public Task<MainResponse> InternalTransferAsync(InternalTransferRequest internalTransferRequest);
        public Task<MainResponse> FundsTransferRTGSAsync(FundsTransferRTGSRequest fundsTransferRTGSRequest);
        public Task<MainResponse> TransactionReversalAsync(TransactionReversalRequest transactionReversalRequest);
        public Task<MainResponse> EFTTransferAsync(EFTTransferRequest eFTTransferRequest);
        public Task<MainResponse> BatchIBTrxAsync(BatchIBTrxRequest batchIBRequest);
        public Task<MainResponse> CardlessWithdrawalAsync(CardlessWithdrawal cardlessWithdrawal);
        public Task<MainResponse> AgentCardlessWithdrawalAsync(AgentCardlessWithdrawal agentcardlessWithdrawal);
        public Task<MainResponse> AgentCardlessWithdrawalValidateAsync(AgentCardlessWithdrawalValidate agentCardlessWithdrawalValidate);

        public Task<MainResponse> GetExchangeRatesAsync(GetExchangeRatesRequest getExchangeRatesRequest);
        public Task<MainResponse> GetTradeFinanceRequestAsync(GetTradeFinanceRequest getTradeFinanceRequest);

        public Task<MainResponse> CardlessWithdrawalReedemAsync(CardlessWithdrawalReedem cardlessWithdrawal);
    }
}
