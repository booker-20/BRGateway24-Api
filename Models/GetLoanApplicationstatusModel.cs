namespace BRGateway24.Models
{
    public class GetLoanApplicationstatusModel
    {
    }
    public class LoanApplicationstatusRequest
    {

        //public string RequestID { get; set; }
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string IDNumber { get; set; }
        public string MobileNumber { get; set; }

    }
    public class LoanAppraisalDetailsRequest
    {

        //public string RequestID { get; set; }
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        //public string TopCountTrx { get; set; }

    }
    public class LoanDocumentRequest
    {

       // public string RequestID { get; set; }
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        //public string TopCountTrx { get; set; }

    }

    public class LoanAppraisalStatusRequest
    {

       // public string RequestID { get; set; }
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
       // public string TopCountTrx { get; set; }

    }//GetLoanSector

    public class LoanScheduleRequest
    {

      //  public string RequestID { get; set; }
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
       // public string TopCountTrx { get; set; }

    }

    public class LoanSectorRequest
    {

        //public string RequestID { get; set; }
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string LNSeries { get; set; }

    }
}
