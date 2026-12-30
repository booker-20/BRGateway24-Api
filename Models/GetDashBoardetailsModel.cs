namespace BRGateway24.Models
{
    public class GetDashBoardetailsModel
    {
    }

    public class GetDashBoardetailsRequest
    {

        public string ClientID { get; set; }
        public string AccountID { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }

    }

    public class MainGetDashboardResponse
    {
        public string OurBranchID { get; set; }
        public Response resp { get; set; }
        public string UniqueKey { get; set; }
        public string strCode { get; set; }
    }
}
