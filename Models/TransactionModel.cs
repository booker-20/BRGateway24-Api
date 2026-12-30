using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.Xml;
using Newtonsoft.Json;
using System.Collections.Generic;


namespace BRGateway24.Models
{
    public class TransactionModel
    {

    }
    public class MultiTransaction
    {
        public MultiTransactionQuantam[] body { get; set; }
        public string SessionID { get; set; } = "";
    }
    public class ConfirmTransaction
    {
        public string transactionReference { get; set; }
    }
    public class SingleTransaction
    {
        public SingleTransactionModel body { get; set; }
        public string SessionID { get; set; } = "";
    }
    public class SingleTransactionModel
    {
        public string transactionType { get; set; }
        public string debitAccountId { get; set; }
        public string debitCurrency { get; set; }
        public string creditAccountId { get; set; }
        public string debitAmount { get; set; }
        public string creditCurrency { get; set; }
        public string orderingCustomerName { get; set; }
        public string thirdPartyRef { get; set; }
        public string paymentDetail { get; set; }
    }
    public class TransactionQuantam
    {
        public string transactionType { get; set; }
        public string debitCurrency { get; set; }
        public string debitAccountId { get; set; }
        public string creditAccountId { get; set; }
        public string debitAmount { get; set; }
        public string creditCurrency { get; set; }
        public string orderingCustomerName { get; set; }
        public string thirdPartyRef { get; set; }
        public string paymentDetail { get; set; }
    }
    public class MultiTransactionQuantam
    {
        //public string transactionType { get; set; }
        public string debitCurrency { get; set; }
        public string debitAccountId { get; set; }
        public string creditAccountId { get; set; }
        public string debitAmount { get; set; }

        public string thirdPartyRef { get; set; }
        //public string paymentDetail { get; set; }
    }
    public class InternalTransferRequest
    {
        public string FromAccountID { get; set; }
        public string FromMobileNo { get; set; }
        public string FromName { get; set; }
        public string ToBranchID { get; set; }
        public string ToAccountID { get; set; }
        public double TrxAmount { get; set; }
        public string CRTransactionDescription { get; set; }
        public string DRTransactionDescription { get; set; }
        public string TrxDescriptionID { get; set; }
        public string UniqueID { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }
        public string TrxTraceNo { get; set; }

    }
    public class FundsTransferRTGSRequest
    {
        [HiddenInput]
        public string AuditID { get; set; }
        public string FromAccountID { get; set; }
        public string ToBankID { get; set; }
        public string ToBranchID { get; set; }
        public string ToAccountID { get; set; }
        public string TrxAmount { get; set; }
        public string CurrencyID { get; set; }
        public string TrxDescriptionID { get; set; }
        public string TransactionDescription { get; set; }
        public string UniqueID { get; set; }
        public string TrxSource { get; set; }
    }
    public class TransactionReversalRequest
    {
        public string EventID { get; set; }
        public double TrxAmount { get; set; }
        public string ReferenceNo { get; set; }
        public string ToName { get; set; }
        public string ToMobileNo { get; set; }
        public string UniqueID { get; set; }

    }

    public class GetExchangeRatesRequest
    {
        public string Date { get; set; }
    }

    public class GetTradeFinanceRequest
    {
        public string ReferenceNo { get; set; }

    }

    public class EFTTransferRequest
    {
        [Required]
        public string FromAccountID { get; set; }

        [Required]
        public string ToBranchID { get; set; }
        [Required]
        public string ToBankID { get; set; }

        [Required]
        public string ToAccountID { get; set; }

        [Required]
        public string BeneficiaryName { get; set; }

        [Required]
        public string TransactionDescription { get; set; }

        [Required]
        public string TrxAmount { get; set; }

        [Required]
        public string TrxBranchID { get; set; }

        [Required]
        public string TrxDescription { get; set; }

        [Required]
        public string InstrumentTypeID { get; set; }
    }

    public class CardlessWithdrawal
    {

        public string OurBranchID { get; set; }
        public string FromAccountID { get; set; }
        public string ToBranchID { get; set; }
        public string ToAccountID { get; set; }
        public double TrxAmount { get; set; }

        public string crTransactionDescription { get; set; }
        public string drTransactionDescription { get; set; }
        public string TrxDescriptionID { get; set; }
        public string TrxTraceNo { get; set; }
        public string strTrxFlag { get; set; }



    }
    public class AgentCardlessWithdrawal
    {


        public string AccountID { get; set; }
        public double TrxAmount { get; set; }




    }

    public class AgentCardlessWithdrawalValidate
    {

        public string FromAccountID { get; set; }
        public string OTP { get; set; }
        public int Amount { get; set; }
        public string ToAccountID { get; set; }
        public string TrxDescriptionID { get; set; }
        public string AgentAccountID { get; set; }

    }


    public class CardlessWithdrawalReedem
    {
        public string AccountID { get; set; }
        public double TrxAmount { get; set; }
        public string OTP { get; set; }
    }

    public class BulkTransactionDetails
    {

        public string OurBankID { get; set; }
        public string AccountID { get; set; }
        public string AccountType { get; set; }
        public string Amount { get; set; }
        public string OurBranchID { get; set; }
        public string TrxType { get; set; }
        public string ChargeParty { get; set; }
        public string ChargeAmount { get; set; }
        public string ChargeAccount { get; set; }
        public string ChargeIncAccount { get; set; }
        public string InOneTrx { get; set; }
        public string Description { get; set; }
        public string OperatorID { get; set; }

    }
    public class BulkInternalTransferRequest
    {
        public string OurBranchID { get; set; }
        public string AccountType { get; set; }
        public string AccountID { get; set; }
        public string TrxType { get; set; }
        public string Amount { get; set; }
        public string BankID { get; set; }
        public string BranchID { get; set; }
        public string TheirAccount { get; set; }
        public int VoucherCode { get; set; }
        public string ReturnCode { get; set; }
        public string DrawerOrPayee { get; set; }
        public string Beneficiary { get; set; }
        public string ChargeAmount { get; set; }
        public string Notes { get; set; }

    }
    public class NewDataSet
    {

        [JsonProperty("Table")]
        public List<BulkInternalTransferRequest> Table { get; set; }
    }

    public class BatchIBTrxRequest
    {

        [JsonProperty("TransactionDetails")]
        public List<BulkTransactionDetails> TransactionDetails { get; set; }
        //// public BulkInternalTransferRequest TransactionDetails { get; set; }


        [JsonProperty("NewDataSet")]
        //public List<NewDataSet> NewDataSet { get; set; }

        public NewDataSet NewDataSet { get; set; }

    }



}
