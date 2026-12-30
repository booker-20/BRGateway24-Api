namespace BRGateway24.Models
{
    public class ChequeModel
    {
        
    }

    public class ChequeBookRequest
    {
        public string RequestID { get; set; }
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string NoOfLeaves { get; set; }
    }

    public class GetBranch
    {

    }

    public class StopChequePayment
    {
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string RequestReferenceID { get; set; }
        public int StartChequeID { get; set; }
        public int EndChequeID { get; set; }
        public string StopPaymentReasonID { get; set; }
        public string StopPaymentReason { get; set; }
        public string ChequeAmount { get; set; }
        public string Image { get; set; }

    }

    public class NotifyLostCheque
    {
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string RequestReferenceID { get; set; }
        public int StartChequeID { get; set; }
        public int EndChequeID { get; set; }
        public string StopPaymentReasonID { get; set; }
        public string StopPaymentReason { get; set; }
        public string ChequeAmount { get; set; }

    }

    public class GetChequeStatus
    {
        public string AccountID { get; set; }

    }

}
