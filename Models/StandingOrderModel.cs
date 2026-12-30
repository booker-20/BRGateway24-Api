namespace BRGateway24.Models
{
    public class StandingOrderModel
    {
    }

    public class StandingOrderRequest
    {
        public string OurBranchID { get; set; }
        public string SITypeID { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string DebitAccountID { get; set; }
        public string TrfCurrencyID { get; set; }
        public double Amount { get; set; }
        public string TrfFrequencyID { get; set; }
        public DateTime FirstExecutionDate { get; set; }
        public int RegularExecutionDay { get; set; }
        public int NoOfExecutions { get; set; }
        public DateTime? LastExecutionDate { get; set; }
        public string ChargeTypeID { get; set; }
        public string CreditAccountBankID { get; set; }
        public string CreditAccountBranchID { get; set; }
        public string CreditAccountID { get; set; }
        public string Narration { get; set; }

    }


    public class ClientStandingOrders
    {

        public required string ClientID { get; set; }

    }

    public class StopStandingOrder
    {
        public required string SIID { get; set; }
        public  string ReferenceNo { get; set; }
        public string StoppedReason { get; set; }

    }


}
