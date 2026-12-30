using BRGateway24.Repository;
using FastMember;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Data.SqlClient;
using PhoneNumbers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace BRGateway24.DataAccess
{
    public static class Constants
    {
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("1234567890123456");
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("1234567890123456");
        static HashSet<string> generatedTokens = new HashSet<string>();

        
        public static string GetConnectionString(string DBType, string DBServerName, string DatabaseName, string DBUserName, string DBUserPassword, string AppName = "")
        {
            string dbPort = DBServerName.Substring(DBServerName.Contains(',') ? DBServerName.IndexOf(',') : 0);
            DBUserPassword = DBClient.BRUserPassword(DBUserPassword);
            DBUserName = DBClient.BRUserName(DBUserName);
            AppName = string.IsNullOrEmpty(AppName) ? "BRGateway24API" : AppName;
            string strConnection;
            switch (DBType)
            {
                case "SQLSERVER":
                    strConnection = string.Format("Data source={0};Initial Catalog={1};User id={2};Password={3};Integrated Security=false;persist security info=True;App={4};MultipleActiveResultSets=false;",
                        DBServerName, DatabaseName, DBUserName, DBUserPassword, AppName);
                    break;
                case "MYSQL":
                    dbPort = string.IsNullOrEmpty(dbPort) ? "3306" : dbPort;
                    strConnection = string.Format("Server={0};Database={1};Uid={2};pwd={3};port={4};",
                        DBServerName, DatabaseName, DBUserName, DBUserPassword, dbPort);
                    break;
                case "ORACLE":
                    strConnection = string.Format("Data Source={0};user ID={1};password={2};",
                       DatabaseName, DBUserName, DBUserPassword);
                    break;
                default:
                    strConnection = string.Format("Data source={0};Initial Catalog={1};User id={2};Password={3};persist security info=True;App={4}",
                        DBServerName, DatabaseName, DBUserName, DBUserPassword, AppName);
                    break;
            }


            return strConnection;
        }


        //public static T ConvertToObject<T>(this SqlDataReader rd) where T : class, new()
        //{
        //    string fieldName = string.Empty;
        //    Type type = typeof(T);
        //    var accessor = TypeAccessor.Create(type);
        //    var members = accessor.GetMembers();
        //    var t = new T();

        //    for (int i = 0; i < rd.FieldCount; i++)
        //    {
        //        if (!rd.IsDBNull(i))
        //        {
        //            fieldName = rd.GetName(i);

        //            if (members.Any(m => string.Equals(m.Name, fieldName, StringComparison.OrdinalIgnoreCase)))
        //            {
        //                accessor[t, fieldName] = rd.GetValue(i);
        //            }
        //        }
        //    }

        //    return t;
        //}


        public static T ConvertToObject<T>(this SqlDataReader rd) where T : class, new()
        {
            var type = typeof(T);
            var t = new T();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                if (rd.HasRows && rd.FieldCount > 0 && rd.GetColumnSchema().Any(c => string.Equals(c.ColumnName, property.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    if (!property.CanWrite) continue;

                    var value = rd[property.Name];

                    if (property.PropertyType.IsClass && property.PropertyType != typeof(string))
                    {
                        var nestedObject = Activator.CreateInstance(property.PropertyType);
                        var nestedReader = rd.GetChildReader(property.Name);
                        var nestedObjectConverted = nestedReader.ConvertToObject(property.PropertyType);
                        property.SetValue(t, nestedObjectConverted);
                    }
                    else if (typeof(System.Collections.IEnumerable).IsAssignableFrom(property.PropertyType) && property.PropertyType != typeof(string))
                    {
                        var itemType = property.PropertyType.GetGenericArguments().First();
                        var list = Activator.CreateInstance(typeof(List<>).MakeGenericType(itemType)) as System.Collections.IList;

                        var collectionReader = rd.GetCollectionReader(property.Name);
                        while (collectionReader.Read())
                        {
                            var item = collectionReader.ConvertToObject(itemType);
                            list.Add(item);
                        }
                        property.SetValue(t, list);
                    }
                    else
                    {
                        if (value != DBNull.Value)
                        {
                            property.SetValue(t, Convert.ChangeType(value, property.PropertyType));
                        }
                    }
                }
            }

            return t;
        }

        private static SqlDataReader GetChildReader(this SqlDataReader rd, string propertyName)
        {
            throw new NotImplementedException();
        }

        private static SqlDataReader GetCollectionReader(this SqlDataReader rd, string propertyName)
        {
            throw new NotImplementedException();
        }

        private static object ConvertToObject(this SqlDataReader rd, Type type)
        {
            throw new NotImplementedException();
        }


        public const string BRAUTHENTICATEUSER = "p_AuthenticateApiUserGwy24";
        public const string BRUPDATELOGINSTATUS = "p_UpdateLoginStatusGwy24";
        public const string VALIDATETOKEN = "p_GatewayAPIAccessGwy24";
        public const string CLIENTONBOARDING = "p_AddEditClientsGwy24";
        public const string CORPRATEONBOARDING = "p_AddEditClientsGwy24";
        public const string JOINTONBOARDING = "p_AddEditCorporateClientsGwy24";
        public const string GROUPONBOARDING = "p_AddEditClientsGwy24";
        public const string CLIENTIMAGES = "p_AddEditClientImagesGwy24";
        public const string CLIENTDOCUEMENTS = "p_AddEditWFAdvDocumentsGwy24";
        public const string GETCLIENT = "p_GetClientGwy24";
        public const string GETCLIENTDETAILS = "p_GetClientDetailsServiceGwy24";
        public const string GETCLIENTACCOUNTS = "p_GetClientAccountsGwy24";
        public const string GETCLIENTLNELIGIBILITY = "p_GetClientEligibilityGwy24";
        public const string CLIENTSIGNATORYDETAILS = "p_GetFaydaDetailsGwy24";
        public const string ACCOUNTSIGNATORIES = "p_GetAccountSignatoriesDetailsConfirmationGwy24";
        public const string AUDITLOG = "p_AddEditAPIAuditLogGwy24";
        public const string CLIENTRELATIONONBOARDING = "p_AddEditClientRelationsGwy24";
        public const string CLIENTBYUNIQUENUMBER = "p_GetClientByUniqueNumberMobileGwy24";
        public const string ADDACCOUNTSERVICE = "p_AddEditCustomerAccountGWY24";
        public const string DMSDOCUMENTSVERIFICATION = "p_DMSDocumentsVerificationsGwy24";
        public const string DMSBOARDAPPROVAL = "p_DMSBoardApprovalGwy24";
        public const string ADDCHAMA = "p_AddEditCorporateClientsGwy24";
        public const string GETBRANCH = "p_GetBranchesGwy24";
        public const string GETSECURITYQUESTION = "p_GetSecurityQuestionGwy24";
        public const string FORGOTPASSWORD = "p_ForgotPasswordGwy24";
        public const string ADDSTANDINGINSTRUCTION = "p_AddEditSITransferGwy24";
        public const string GETSTANDINGINSTRUCTION = "p_GetClientSIDetailsGwy24";
        public const string STOPSTANDINGINSTRUCTION = "p_StopSITransferGwy24";
        public const string ADDLOANREFINANCE = "p_AddEditLoanRefinanceGwy24";
        public const string GETCUSTOMERLOANSQUERY = "p_GetCustomerLoansQueryGwy24";
        public const string BRAUDITLOG = "p_AddAuditLogInformationGwy24";
        public const string GETMINISTATEMENT = "p_GetMiniStatementGwy24";
        public const string DASHBOARDETAILS = "p_DashBoardetailsGwy24";
        public const string GETSTATEMENT = "p_GetStatementGwy24";
        public const string GETFULLSTATEMENT = "p_GetfullStatementGwy24";
        public const string GETEMAILSTATEMENT = "p_GetEmailFullStatement";
        public const string GETLOANAPPLICATIONSTATUS = "p_GetLoanApplicationStatusGwy24";
        public const string GETLOANWFDOC = "p_GetLoanWFAdvDocumentsGwy24";
        public const string GETLOANSCHEDULE = "p_GetLoanScheduleGwy24";
        public const string GETLOANSECTOR = "p_GetLoanSectorsGwy24";



        //cheque Added 23-10-2024
        public const string REQUESTCHEQUEBOOK = "p_AddChequeRequestGwy24";
        public const string STOPCHEQUEPAYMENT = "p_StopChequePaymentGwy24";
        public const string NOTIFYLOSTCHEQUE = "p_StopChequePaymentGwy24"; //"p_NotifyLostChequeGwy24"; same purpose, lost cheque/stop payment
        public const string GETCHEQUESTATUS = "p_GetChequeStatusGwy24";


        //public const string GETMEMBEREXITDETAILS = "p_GetLoanSectorsGwy24";
        //public const string GETPRODUCTLIST = "p_GetLoanSectorsGwy24";
        //public const string GETPRODUCTWORKFLOW = "p_GetLoanSectorsGwy24";

        public const string GETMEMBEREXITDETAILS = "p_GetMemberExitDetailsGWY24";

        //Products
        public const string GETPRODUCTLIST = "p_GetProductListGwy24";
        public const string GETPRODUCTWORKFLOW = "p_GetProductWorkflowGwy24";

        public const string LOANCALCULATOR = "p_GetLoanInstalmentGwy24";
        public const string LOANCALCULATORMIN = "p_CalculateLoanScheduleGwy24";

        public const string ONBOARDINGCALLBACK = "CustomerLMSRegistrationCallback/registration";
        //DivRates
        public const string GETCUSTOMERDIVREBATES = "P_GetDividentRebatesGwy24";
        public const string POSTCUSTOMERDIVREBATES = "p_PostDividendRebatesGwy24";

        //Transactions  
        // public const string CARDLESSWITHDRWAL = "p_CardlessWithdrawalGenGwy24";
        public const string CARDLESSWITHDRWAL = "p_ChannelInternalTransferRequestGwy24";
        public const string GETEXCHANGERATES = "p_GetDailyExchangeRatesGWY24";
        public const string GETTRADEFINANCE = "p_GetTradeFinanceGWY24";
        public const string AGENTCARDLESSWITHDRWAL = "p_AgentChannelInternalTransferRequestGwy24";
        public const string AgentCardlessWithdrawalValidate = "p_AgentChannelInternalTransferValidateGwy24";


        // public const string CARDLESSWITHDRWALREEDEM = "p_CardlessWithdrawalReedemGwy24";
        public const string CARDLESSWITHDRWALREEDEM = "p_ChannelInternalTransferPostGwy24";

        public const string INTERNALTRANSFER = "p_ChannelInternalTransferGwy24";
        public const string FUNDSTRANSFERRTGS = "p_AddEditFundsTransferRTGSGwy24";
        public const string TRANSACTIONREVERSAL = "p_TransactionReversalGwy24";
        public const string EFTTRANSFER = "p_IBEFTClearingGWY24";
        public const string BATCHIB = "sp_UploadBatchIBTrxgWY24";

        //Loans   BatchIBTrx
        public const string LOANAPPLICATION = "p_ShortTermLNRequestGwy24";
        public const string LOANONPHONEPAYMENT = "p_LoanOnPhonePaymentGwy24";
        public const string LOANONPHONEREQUEST = "p_LoanOnPhoneRequestGwy24";
        public const string LOANONPHONEBALANCE = "p_LoanOnPhoneBalanceGwy24";
        public const string LOANONPHONELIMIT = "p_LoanOnPhoneLimitGwy24";
        public const string WFLOANAPPLICATION = "p_AddEditWFLoanApplicationGwy24";
        public const string REJECTLOANAPPLICATION = "p_RejectLoanApplicationGwy24";
        public const string MAINTAINLOANDOCUMENTS = "p_AddEditEditWFAdvDocumentsImagesGwy24";
        public const string LOANBOARDCOMMITTEE = "p_GetLoanBoardCommitteeGwy24";
        public const string CONSOLIDATIONDETAILS = "p_AddEditConsolidationDetailsGwy24";


        public const string LOANREPAYMENT = "P_LoanRepaymentGwy24";
        public const string LOANBALANCE = "P_LoanBalanceGwy24";
        public const string LOANDETAILS = "P_GetLoanDetailsGwy24";
        public const string ADDSWIFTOUTGOINGIB = "P_AddEditSwiftOutgoingIBGWY24";
        public const string ClientLOANHistoryDETAILS = "P_GetClientLoansHistoryDetails";


        public const string MAINTAINGUARATORS = "p_AddEditWFAdvGuarantorsGWY24";

        public const string LOANEMPLOYMENTDETAILS = "p_AddEditWFEmploymentDetailsGwy24";

        public const string GETWFLOANGUARANTORS = "p_GetWFAdvGuarantorsGwy24";
        public const string GETWFLOANGUARANTEED = "p_GetWFAdvGuaranteedRequestGwy24";
        public const string GETGUARANTORELIGIBILITY = "p_GetGuarantorEligibilityGwy24";


        //Account
        public const string ACCOUNTBALANCE = "p_GetAccountBalance_MobileGwy24";
        public const string  ACCOUNTBALANCEQUANTAM    = "p_GetAccountBalance_GTWY";
        public const string ACCOUNTDETAILS = "p_GetAccountDetails_MobileGwy24";
        public const string ACCOUNTVERIFICATIONDETAILS  = "p_GetAccountVerificationDetails_GTY24";
        public const string ACCOUNTPROFILEDETAILSQUATUM = "p_GetAccountKYC_GTWY";
        public const string GETBRANCHLIST = "p_BranchList_GTWY";
        public const string GetClientLoanHistory = "P_GetClientLoansHistoryDetails";
        public const string GetAccountsListQuantam = "P_GetClientAccountsDetails";
        public const string AccountTransactionHistory = "P_GetAccountTransactionsHistory";
        public const string GETCODES = "p_GetCodesGwy24";
        public const string SingleTransactionQuantam = "P_PostSingleTransactionQuatum";
        public const string MultiTransactionQuantam = "P_PostMultiTransactionQuatum";
        //cards
        public const string ADDCARD = "p_AddEditElectronicCardGwy24";
        public const string BLOCKCARD = "p_DeactivateElectronicCardGwy24";
        public const string UNBLOCKCARD = "p_ActivateElectronicCardGwy24";
        //Welfare
        public const string GETWELFAREAPPLICATION = "GetWelfareApplicationGwy24";
        //Deposits
        public const string FIXEDDEPOSIT = "p_AddFDDepositGWY24";
        public const string GETFDACCOUNTS = "p_GetClientFDAccountsGWY24";
        public const string STOPFDACCOUNTS = "p_StopFDAccountsGWY24";
        public const string FDCALCULATOR = "p_FDCalculatorGWY24";
        public const string GETGOALBASEDSAVING = "p_AddEditRDApplicationGWY24";
        


        public static string FormatMobile(string mobile, string CountryCode)
        {
            string mobileNo = mobile;

            PhoneNumber pn = PhoneNumberUtil.GetInstance().Parse(mobileNo, CountryCode);
            mobileNo = PhoneNumberUtil.GetInstance().Format(pn, PhoneNumberFormat.INTERNATIONAL);
            //Remove White space in between
            mobileNo = new string(mobileNo.ToCharArray().Where(c => !Char.IsWhiteSpace(c)).ToArray());
            return mobileNo;
        }

        public static string ConvertToBase64(string str)
        {
            byte[] jsonBytes = Encoding.UTF8.GetBytes(str);
            string base64String = Convert.ToBase64String(jsonBytes);
            return base64String;
        }

        private static string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // Method to encrypt the string
        public static string Encrypt(string input)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var sw = new StreamWriter(cs))
                    {
                        sw.Write(input);
                    }

                    byte[] encryptedBytes = ms.ToArray();
                    return Convert.ToBase64String(encryptedBytes);
                }
            }
        }

        // Method to decrypt the string
        public static string Decrypt(string input)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream(Convert.FromBase64String(input)))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        public static string GenerateUniqueToken(int length)
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";  // Uppercase and digits only
            string token;

            do
            {
                token = new string(Enumerable.Range(0, length)
                    .Select(_ => chars[random.Next(chars.Length)])
                    .ToArray());
            } while (generatedTokens.Contains(token));  // Check if the token is already generated

            generatedTokens.Add(token);  // Store the token to prevent future duplication

            return token;
        }
    }
//public class ApiService
//    {
//        private static readonly HttpClient client = new HttpClient();

//        public async Task<string> DecOutImageAsync(string val, string url)
//        {
//            var content = new StringContent($"{{\"val\":\"{val}\"}}", null, "application/json");
//            var request = new HttpRequestMessage(HttpMethod.Post, url)
//            {
//                Content = content
//            };

//            try
//            {
//                var response = await client.SendAsync(request);
//                response.EnsureSuccessStatusCode();
//                string res = await response.Content.ReadAsStringAsync();
//                return res;
//            }
//            catch (HttpRequestException e)
//            {
//                return $"Request failed: {e.Message}";
//            }    
//        }

//        //public async Task<string> EncInImageAsync(string val, string url)
//        //{
//        //    var content = new StringContent($"{{\"val\":\"{val}\"}}", null, "application/json");
//        //    var request = new HttpRequestMessage(HttpMethod.Post, url)
//        //    {
//        //        Content = content
//        //    };

//        //    try
//        //    {
//        //        var response = await client.SendAsync(request);
//        //        response.EnsureSuccessStatusCode();

//        //        return await response.Content.ReadAsStringAsync();
//        //    }
//        //    catch (HttpRequestException e)
//        //    {
//        //        return $"Request failed: {e.Message}";
//        //    }
//        //}
//        //


//        public async Task<string> EncInImageAsync(string base64Image, string fileName)
//        {
//          string _imageFolderPath = "E:\\IMAGES"; 

//            try
//            {
                
//                if (!Directory.Exists(_imageFolderPath))
//                {
//                    Directory.CreateDirectory(_imageFolderPath);
//                }
//                // Convert base64 to byte array
//                byte[] imageBytes = Convert.FromBase64String(base64Image);
              
//                string filePath = Path.Combine(_imageFolderPath, fileName);

//                await File.WriteAllBytesAsync(filePath, imageBytes);

//                //return $"Image saved successfully: {filePath}";

//                return base64Image;
//            }
//            catch (Exception ex)
//            {
//                return $"Error saving image: {ex.Message}";
//            }
//        }
//    }
}
