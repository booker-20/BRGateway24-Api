using Newtonsoft.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace BRGateway24.Models
{
    public class ClientModel
    {


    }

    public class OnBoardingRequest
    {
        public string MemberNo { get; set; }
        public string MemberTypeID { get; set; }
        public string MemberClassID { get; set; }
        public string MemberCategoryID { get; set; }

        //public string SegmentID { get; set; }
        //public string SubSegmentID { get; set; }

        //public string AgentAccounntID { get; set; }

        public Personal Personal { get; set; }
        public Address Address { get; set; }
        public List<Employment> Employment { get; set; }
        //public List<PhotoAndSignature> PhotoAndSignature { get; set; }
        //public List<Document> Documents { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; }

        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        public List<ProductsAndServices> ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }

    public class MinorOnboarding
    {
        public string MemberNo { get; set; }
        public string MemberTypeID { get; set; }
        public string MemberClassID { get; set; }
        public string MemberCategoryID { get; set; }
        public Personal Personal { get; set; }
        public Address Address { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; }
        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        public List<ProductsAndServices> ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }

    public class CorporateOnBoardingRequest
    {
        public string MemberNo { get; set; }        
        public string MemberClassID { get; set; }
        public string MemberCategoryID { get; set; }
        public Personal Personal { get; set; }
        public Address Address { get; set; }
        public List<Employment> Employment { get; set; }
        //public List<PhotoAndSignature> PhotoAndSignature { get; set; }
        //public List<Document> Documents { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; }
        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        public List<ProductsAndServices> ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }

    public class GroupOnBoardingRequest
    {
        //public string GroupID { get; set; }
        public string MemberTypeID { get; set; }
        public string MemberClassID { get; set; }
        public string MemberCategoryID { get; set; }
        public Personal Personal { get; set; }
        public Address Address { get; set; }
        public List<Employment> Employment { get; set; }
        //public List<PhotoAndSignature> PhotoAndSignature { get; set; }
        //public List<Document> Documents { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; }
        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        public List<ProductsAndServices> ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }
    // AddJointMember
    public class CorprateOnBoardingRequest
    {
        public string MemberNo { get; set; }
        public string MemberTypeID { get; set; }
        public string MemberClassID { get; set; }
        public string MemberCategoryID { get; set; }
        public Corporate Corporate { get; set; }
        public Address Address { get; set; }
        //  public List<Employment> Employment { get; set; }
        //public List<PhotoAndSignature> PhotoAndSignature { get; set; }
        //public List<Document> Documents { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; } 

        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        public List<ProductsAndServices> ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }

    public class JointMemberOnBoardingRequest
    {
        public string MemberNo { get; set; }
        public string MemberTypeID { get; set; }
        public string MemberClassID { get; set; }
        public string MemberCategoryID { get; set; }
        public Corporate Corporate { get; set; }
        public Address Address { get; set; }
        //  public List<Employment> Employment { get; set; }
        //public List<PhotoAndSignature> PhotoAndSignature { get; set; }
        //public List<Document> Documents { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; }
        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        public List<ProductsAndServices> ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }



    public class ClientSearch
    {
        public string MemberNo { get; set; }
        public string MobileNo { get; set; }
        public string IDNumber { get; set; }
    }

    public class Client
    {
        public Personal Personal { get; set; }
        public Address Address { get; set; }
        public List<Employment> Employment { get; set; }
        //public PhotoAndSignature PhotoAndSignature { get; set; }
        public List<Document> Documents { get; set; }

        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; }
        public ProductsAndServices ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }

    public class Personal
    {
        public string Title { get; set; }
        public string MiddleName { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string Nationality { get; set; }
        public string IdentificationType { get; set; }
        public string IdentificationNo { get; set; }
        //public DateTime? IdentificationExpiryDate { get; set; } = null;
        public string MaritalStatus { get; set; } = string.Empty;
        //public string SalesOfficer { get; set; }
        public string RelationshipManager { get; set; } = string.Empty;
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; } = null;

        //public DateTime AgeAsOn { get; set; }
        //public DateTime? AgeAsOn { get; set; } = null;
        public string Resident { get; set; }
        public string IssueBy { get; set; }
        public string Sector { get; set; }
        public DateTime OpenedOn { get; set; }


        public string IDfront { get; set; }
        public string IDback { get; set; }
        public string Signature { get; set; }
        public string Photo { get; set; }
    }

    public class SecurityQuestion
    {
        public string OperatorID { get; set; }        
    }

    public class Address
    {
        //public string AddressType { get; set; }
        public string Address1 { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string PhoneWork { get; set; }
        public string PostalCode { get; set; }
        public string PhoneHome { get; set; }
        public string Mobile { get; set; }
        public string EmailID { get; set; }
    }

    public class Employment
    {
        public string OccupationID { get; set; } = string.Empty;
        public string CompanyType { get; set; } = string.Empty;
        public string EmployerCode { get; set; } = string.Empty;
        public string payrollNo { get; set; } = string.Empty;
        public string WorkPermitNo { get; set; } = string.Empty;
        public string TRAPin { get; set; }
        public decimal RentExpenses { get; set; }
        public decimal OtherExpenses { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal MonthlyShareDeposit { get; set; }
        public string Designation { get; set; } = string.Empty;
        //public DateTime? WorkingSince { get; set; } = null;
        public decimal GrossIncome { get; set; }
        public decimal FamilyIncome { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal NetSavings { get; set; }
        public decimal ShareCapital { get; set; }
        public string BusinessOwnership { get; set; } = string.Empty;
        public string BusinessLine { get; set; } = string.Empty;
        public string BusinessStartedYear { get; set; } = string.Empty;
        public string Comments { get; set; }
        public string NoOfEmployee { get; set; } = string.Empty;
    }

    public class PhotoAndSign
    {
        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
    }

    //public class PhotoAndSignature
    //{
    //    //public string ClientID { get; set; }
    //    // public string ImageType { get; set; }

    //    public string IDfront { get; set; }
    //    public string IDback { get; set; }
    //    public string Signature { get; set; }
    //    public string Photo { get; set; }
    //}

    public class Documents
    {
        public List<Document> document { get; set; }
    }
    public class Document
    {
        public string ClientID { get; set; }
        public string DocumentID { get; set; }
        public string DocumentType { get; set; }
        public string Location { get; set; }
        public string DocumentImage { get; set; }
        public string Remarks { get; set; }
        public string ReceivedBy { get; set; }
        public DateTime ReceivedDate { get; set; }
    }

    //public class ClientRelation
    //{
    //    public string MemberRelation { get; set; }
    //    public string Title { get; set; }
    //    public string FirstName { get; set; }
    //    public string MiddleName { get; set; }
    //    public string LastName { get; set; }
    //    public string EmailID { get; set; }
    //    public string Mobile { get; set; }
    //    public string Gender { get; set; }
    //    public string Relation { get; set; }
    //    public string RelationType { get; set; }i
    //}

    public class ClientRelationNew
    {
        public string ClientID { get; set; }

        public string Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EmailID { get; set; }
        public string RelatedClientID { get; set; }
        public string RelationID { get; set; }
        public string ClientToRelationID { get; set; }
        public string RelationRefNo { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; } 
        //public string DateOfBirth { get; set; }
        public string SharePercent { get; set; }
        public string RelationType { get; set; }

        public string Relation { get; set; }

        public string PassportNo { get; set; }
    }


    public class ClientByUniqueNumber
    {
        public string Identifier { get; set; }
        public string UniqueNumber { get; set; }        

    }
    public class GetClientDetails
    {
        public string AccountID { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }
    }

    public class GetClientAccounts
    {
        public string ClientID { get; set; }
        public string IdentityTypeID { get; set; }
        public string IdentityValue { get; set; }
        public string SourceID { get; set; }
    }

    public class GetClientLnEligibility
    {
        public string MemberID { get; set; }
        public string ProductID { get; set; }
    }
    public class MemberExit
    {
        public string GroupID { get; set; }

        public string SubGroupID { get; set; }

        public string ClientID { get; set; }

        public string ExitTypeID { get; set; }

        public string ProcessID { get; set; }
    }

    public class ProductsAndServices
    {
        public string ProductID { get; set; }
    }

    public class SpecialOffers
    {
        public bool CanSendAssociateSpecialOffer { get; set; }
        public bool CanSendOurSpecialOffers { get; set; }
        public bool StatementOnline { get; set; }
        public bool MobileAlert { get; set; }
    }

    public class MainResponse
    {
        public string OurBranchID { get; set; }
        public Response resp { get; set; }
    }
    public class    ExternalMainResponse
    {

        /*public Response resp { get; set; }*//* = new Response() 
        {
             Status= Status,OutputJSON= OutputJSON, Message=Message
        };*/
        public string Status { get; set; }
        public JToken OutputJSON { get; set; }//JToken
        public string Message { get; set; }
        public string MessageID { get; set; }

    }

    public class OnBoardingCallBackRequest
    {
        public Response response { get; set; }
        public string AccountNo { get; set; }
        public string ClientID { get; set; }
        public string RequestID { get; set; }

    }

    public class LoginReq
    {
        public MainResponse response { get; set; }
        public string AccessToken { get; set; }
    }

    public class GetMemberExitDetails
    {
        public string PhoneNumber { get; set; }
        public string IDNumber { get; set; }
    }

    public class ForgotPasswordRequest
    {
        public required string OperatorID { get; set; }
        public required string SwcurityQuestion { get; set; }
        public required string Answer { get; set; }
    }
    public class AddNonResidentMemberRequest
    {
        public string MemberNo { get; set; }
        public string MemberTypeID { get; set; }
        public string MemberClassID { get; set; }
        public string MemberCategoryID { get; set; }
        public Personal Personal { get; set; }
        public Address Address { get; set; }
        public Employment Employment { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; }
        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        public List<ProductsAndServices> ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }
    public class AddChamaRequest
    {
        public string MemberNo { get; set; }
        public string MemberTypeID { get; set; }
        public string MemberClassID { get; set; }
        public string MemberCategoryID { get; set; }
        public Corporate Corporate { get; set; }
        public Address Address { get; set; }
        //public List<ClientRelation> ClientRelation { get; set; }
        //public List<PhotoAndSignature>? photoAndSignature { get; set; }
        public List<ProductsAndServices> ProductsAndServices { get; set; }
        public SpecialOffers SpecialOffers { get; set; }
    }
    public class Corporate
    {
        public string Name { get; set; }
        public string Constitution { get; set; }
        public string Description { get; set; }
        public string IdentificationType { get; set; }
        public string RegistrationNo { get; set; }
        public DateTime RegisteredAt { get; set; }
        public string BusinessStartedYear { get; set; }
        public string NoofEmployeesOrMembers { get; set; }
        public string Comments { get; set; }
        public string WebSite { get; set; }
        public string SalesOfficer { get; set; }
        public string RelationshipManager { get; set; } = string.Empty;
        public string AwaitingWithdrawal { get; set; }
        public string LineofBusiness { get; set; }
        public DateTime DateofRegistration { get; set; }
        public string RegisteredOffice { get; set; }
        public string CertificateNo { get; set; }
        public DateTime OpenedOn { get; set; }
    }

    public class DMSDocumentVerificationModel
    {
        [JsonPropertyName("application_id")]
        public string ApplicationId { get; set; }

        [JsonPropertyName("identification_number")]
        public string IdNumber { get; set; }

        [JsonPropertyName("member_name")]
        public string MemberName { get; set; }

        [JsonPropertyName("mobile_number")]
        public string MobileNumber { get; set; }

        [JsonPropertyName("member_email")]
        public string MemberEmail { get; set; }

        [JsonPropertyName("document_id")]
        public string DocumentId { get; set; }
    }

    public class DMSOnBoardApprovalModel
    {
        [JsonPropertyName("application_id")]
        public string ApplicationId { get; set; }

        [JsonPropertyName("identification_number")]
        public string IdNumber { get; set; }

        [JsonPropertyName("member_name")]
        public string MemberName { get; set; }

        [JsonPropertyName("mobile_number")]
        public string MobileNumber { get; set; }

        [JsonPropertyName("member_email")]
        public string MemberEmail { get; set; }

        [JsonPropertyName("document_id")]
        public string DocumentId { get; set; }
        [JsonPropertyName("board_status")]
        public string BoardStatus { get; set; }
    }
    public class AddAccountServiceRequest
    {
        //public string TitleID { get; set; }
        //public string Name { get; set; }
        //public string Address { get; set; }
        //public string Mobile { get; set; }
        //public string PassportNo { get; set; }
        //public string GenderID { get; set; }
        //public string ProductID { get; set; }
        ////public DateTime DateOfBirth { get; set; }
        //public DateTime? DateOfBirth { get; set; } = null;
        public string OurBranchID { get; set; }
        public string ClientID { get; set; }
        public string ProductID { get; set; }
        public string OperationAccountID { get; set; }



    }

    public class SignatoryDetails
    {
        public string FinNumber { get; set; }
    }
}