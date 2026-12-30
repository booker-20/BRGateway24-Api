using BRGateway24.DataAccess;
using BRGateway24.Repository.Common;
using BRGateway24.Repository.Customers;
using BRGateway24.Repository.Loans;
using BRGateway24.Repository.StandingOrder;
using BRGateway24.Repository.Transactions;

using BRGateway24.Repository.Client;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using SwiftApi.Repository.Security;
using System.Collections.ObjectModel;
using System.Data;
using BRGateway24.Repository.AccountRepo;
using BRGateway24.Repository.DivRebatesRepo;
using BRGateway24.Repository.Cheque;
using BRGateway24.Repository.Cards;
using BRGateway24.Repository.ProductRepo;
using BRGateway24.Repository;
using BRGateway24.Repository.Deposits;
using BRGateway24.Repository.Swift;

namespace BRGateway24.Helpers
{
    public static class ApiRegisterServices
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services, AppSettings appSettings)
        {

            services.AddTransient<ISystemSecurity, SystemSecurity>();
            services.AddTransient<ITransactionsRepo, TransactionsRepo>();
            services.AddTransient<ILoansRepo, LoansRepo>();
            services.AddTransient<ICommonRepo, CommonRepo>();
            services.AddTransient<IClientRepo, ClientRepo>();
            services.AddTransient<IGetDashBoardetailsRepo, GetDashBoardetailsRepo>();
            services.AddTransient<ITransactionsRepo, TransactionsRepo>();
            services.AddTransient<IGetStatementRepo, GetStatementRepo>();
            services.AddTransient<IMiniStatementRepo, MiniStatementRepo>();
            services.AddTransient<IGetLoanApplicationstatusRepo, GetLoanApplicationstatusRepo>();
            services.AddTransient<IGetLoanAppraisalDetailsRepo, GetLoanAppraisalDetailsRepo>();
            services.AddTransient<IGetLoanAppraisalStatusRepo, GetLoanAppraisalStatusRepo>();
            services.AddTransient<IGetLoanDocumentRepo, GetLoanDocumentRepo>();
            services.AddTransient<IGetLoanScheduleRepo, GetLoanScheduleRepo>();
            services.AddTransient<IGetLoanSectorRepo, GetLoanSectorRepo>();
            services.AddTransient<IGetMonthlyStatementRepo, GetMonthlyStatementRepo>();
            services.AddTransient<IAccountRepo, AccountRepo>();
            services.AddTransient<IChequeRepo, ChequeRepo>();
            services.AddTransient<IStandingOrderRepo, StandingOrderRepo>();
            services.AddTransient<IDivRebatesRepo, DivRebatesRepo>();
            services.AddTransient<ICardRepo, CardsRepo>();
            services.AddTransient<IProductRepo, ProductRepo>();
            services.AddTransient<IWelfare, WelfareRepo>();
            services.AddTransient<IDepositsRepo, DepositsRepo>();
            services.AddTransient<ILoanCalculatorRepo, LoanCalculatorRepo>();
            services.AddTransient<IswiftRepo, SwiftRepo>();



            //services.AddTransient<IAccountRepo, AccountRepo>();



            string dbConn = Constants.GetConnectionString(appSettings.DBType, appSettings.DBServerName, appSettings.DatabaseName, appSettings.BRUserName, appSettings.BRUserPassword, "BRGateway24API");



            //configure Serilog Logger
            string ErrorLogFile = appSettings.ErrorLogPath + "ApiLogs.txt";
            string myOutputTemplate = "{Timestamp:yyyy-MM-dd HH: mm: ss.fff}[{ Level}] { Message }{ NewLine}{ Exception}";


            string connectionString = dbConn;
            var columnOptions = new ColumnOptions
            {
                AdditionalColumns = new Collection<SqlColumn>
               {
                   new SqlColumn("UserName", SqlDbType.NVarChar)
                 }
            };


            Log.Logger = new LoggerConfiguration()
              .Enrich.FromLogContext()
              .WriteTo.MSSqlServer(connectionString, sinkOptions: new MSSqlServerSinkOptions { TableName = "t_Gateway24Logs" }
              , null, null, LogEventLevel.Information, null, columnOptions: columnOptions, null, null)
              .MinimumLevel.Override("Microsoft", LogEventLevel.Error)//Capture Information and error only  
              .MinimumLevel.Override("System", LogEventLevel.Warning)
               .WriteTo.File(ErrorLogFile, rollingInterval: RollingInterval.Day)//,outputTemplate: myOutputTemplate)
              .CreateLogger();

            return services;
        }
    }
}
