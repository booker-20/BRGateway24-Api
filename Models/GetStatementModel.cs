namespace BRGateway24.Models
{
    public class GetStatementModel
    {
    }
    public class GetStatementRequest
    {

      //  public string RequestID { get; set; }
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }
        //  public string TopCountTrx { get; set; }

    }

    public class EmailFullStatementRequest
    {
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }


    }
}
