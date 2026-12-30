using Microsoft.Identity.Client;

namespace BRGateway24.Models
{
    public class CardsModel
    {
    } 

    public class CardBlockingRequest()
    {
        public string CardID { get; set; }

        public string AccountID { get; set; }

    }

    public class CardUnBlockingRequest()
    {
        public string CardID { get; set; }

        public string AccountID { get; set; }

    

    } 

    public class AddCardRequest()
    {
        public string AccountID { get; set; }   
        public string collectionBranch { get; set; }
        public string CardType { get; set; }
        public string Remarks { get; set; }
      

    }




}


