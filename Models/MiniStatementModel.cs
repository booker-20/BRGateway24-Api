namespace BRGateway24.Models
{
    public class MiniStatementModel
    {
    }

    public class MiniStatementRequest
    {
        
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string TopCountTrx { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }

    }
    public class MonthlyStatementRequest
    {        
        public string OurBranchID { get; set; }
        public string AccountID { get; set; }
        public string TopCountTrx { get; set; }
    }
}
