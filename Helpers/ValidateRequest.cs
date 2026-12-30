using BRGateway24.Models;
using BRGateway24.Repository;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using SeCy;
using Serilog.Context;
using SwiftApi.Repository.Security;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace BRGateway24.Helpers
{
    public class ValidateRequest : ActionFilterAttribute
    {              
        private readonly ISystemSecurity _sysSecurity;
        private readonly AppSettings _appSettings;        
        string token = String.Empty;

        public ValidateRequest(AppSettings appSettings,ISystemSecurity systemSecurity)
        {            
            _appSettings = appSettings;
            _sysSecurity = systemSecurity;
        }
        //public override void OnActionExecuting(ActionExecutingContext context)
        //{
        //    Response resp = new Response();
        //    try
        //    {

        //        if (context.HttpContext.Request.Headers["token"].Count > 0)
        //        {
        //            token = Convert.ToString(context.HttpContext.Request.Headers["token"][0]);
        //        }


        //        if (token == null || token == string.Empty)
        //        {
        //            resp.Status = "999";                    
        //            resp.Message = "User is Not Authorized";

        //            context.Result = new UnauthorizedObjectResult(resp);
        //            return;
        //        }

        //        token = Encoding.UTF8.GetString(Convert.FromBase64String(token));

        //        HeaderRequest headerReq = JsonConvert.DeserializeObject<HeaderRequest>(token);

        //        int ExpiryTime = _appSettings.Expiry;
        //        DateTime tNmow = DateTime.Now;
        //        double timDiff = (tNmow - DateTime.ParseExact(headerReq.RequestTime,"dd-MMM-yyyy HH:mm",CultureInfo.InvariantCulture)).TotalMinutes;

        //        if(timDiff>ExpiryTime)
        //        {
        //            resp.Status = "999";
        //            resp.Message = "Token Expired";
        //            context.Result = new BadRequestObjectResult(resp);
        //            return;
        //        }

        //        if (_sysSecurity.ValidRequest(headerReq, out resp,false))
        //        {

        //            //context.Result = new OkResult();

        //            return;
        //        }
        //        else
        //        {
        //            //resp.Status = "999";                    
        //            //resp.Message = "Bad Request";

        //            context.Result = new BadRequestObjectResult(resp);
        //            return;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        resp.Status = "999";                
        //        resp.Message = "Severe Error has occured";

        //        context.Result = new BadRequestObjectResult(resp);
        //        return;
        //    }


        //}
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Response resp = new Response();
            try
            {
                string token = null; // Ensure token is declared

                if (context.HttpContext.Request.Headers["token"].Count > 0)
                {
                    // 1. Get the raw string from the header
                    string rawToken = Convert.ToString(context.HttpContext.Request.Headers["token"][0]);

                    // 2. CLEAN THE TOKEN: Remove double quotes, carriage returns, newlines, and trim spaces
                    if (!string.IsNullOrEmpty(rawToken))
                    {
                        token = rawToken
                            .Replace("\"", "")   // Removes accidental quotes
                            .Replace("\r", "")   // Removes carriage returns (Windows line breaks)
                            .Replace("\n", "")   // Removes newlines (Unix/HTML line breaks)
                            .Trim();             // Removes leading/trailing spaces
                    }
                }

                if (string.IsNullOrEmpty(token))
                {
                    resp.Status = "999";
                    resp.Message = "User is Not Authorized";

                    context.Result = new UnauthorizedObjectResult(resp);
                    return;
                }

                // 3. Now it is safe to decode from Base64
                token = Encoding.UTF8.GetString(Convert.FromBase64String(token));

                HeaderRequest headerReq = JsonConvert.DeserializeObject<HeaderRequest>(token);

                int ExpiryTime = _appSettings.Expiry;
                DateTime tNmow = DateTime.Now;
                double timDiff = (tNmow - DateTime.ParseExact(headerReq.RequestTime, "dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture)).TotalMinutes;

                if (timDiff > ExpiryTime)
                {
                    resp.Status = "999";
                    resp.Message = "Token Expired";
                    context.Result = new BadRequestObjectResult(resp);
                    return;
                }

                if (_sysSecurity.ValidRequest(headerReq, out resp, false))
                {
                    return;
                }
                else
                {
                    context.Result = new BadRequestObjectResult(resp);
                    return;
                }
            }
            catch (Exception ex) // You can log 'ex' here to see the exact error if it still fails
            {
                resp.Status = "999";
                resp.Message = "Severe Error has occured";

                context.Result = new BadRequestObjectResult(resp);
                return;
            }
        }



    }
}
