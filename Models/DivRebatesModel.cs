using BRGateway24.Models;

namespace BRGateway24.Models
{
    public class DivRebatesModel
    {

    }

    public class DivRebatesRequest
    {
        public string ClientID { get; set; }
        public string ComponentID { get; set; }
        public string Year { get; set; }
    }

    public class DivRebatesPostData
    {
        public string OurBranchID { get; set; }
        public string Year { get; set; }
        public string ClientID { get; set; }
        public string UniqueTRXID { get; set; }
        public string TrxSource { get; set; }
        public string OperatorID { get; set; }
    }

    public class DivRebatesPosMetaData
    {
        public string ToAccountID { get; set; }
        public string Amount { get; set; }
        public string PercentageAllocation { get; set; }
        public string FromAccountID  { get; set; }
        public string ClientID { get; set; }

    }


    public class DivRebatesPost
    {

        public DivRebatesPostData divrebatespostdata { get; set; }
        public List<DivRebatesPosMetaData> divrebatespostmetadata { get; set; }
    }


}






///}
