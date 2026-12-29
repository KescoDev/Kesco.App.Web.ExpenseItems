using System;
using System.Configuration;
using System.Web;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Buh;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2._1s;

namespace expenseItems
{
    public class Global : HttpApplication
    {
        public static string styles = ConfigurationSettings.AppSettings["URI_styles"];
        public static string styles_cache = System.Configuration.ConfigurationSettings.AppSettings["URI_styles_cache"];
        public static string setting_srv = ConfigurationSettings.AppSettings["URI_setting_srv"];
        public static string ds_person = ConfigurationSettings.AppSettings["DS_person"];

        public static string domain
        {
            get
            {
                var d = ConfigurationSettings.AppSettings["domain"];
                if (d == null || d.Length == 0) d = "kescom.com";
                return d;
            }
        }

        protected void Application_Start(Object sender, EventArgs e)
        {
            var log = new LogModule(Settings.appName);
            log.Init(Settings.smtpServer, Settings.email_Support);
            log.OnDispose += log_OnDispose;
            Logger.Init(log);

            Env.DBM_Config = new ConfigModule();
            Kesco.Lib.Web.DataObjectModel.Env.Buh = new BuhModule();
            Kesco.Lib.Web.DataObjectModel.Env.Corporate = new CorporateModule();
            Kesco.Lib.Web.DataObjectModel.Env._1s = new _1sModule();
        }

        private void log_OnDispose(LogModule sender)
        {
            sender.Init(Settings.smtpServer, Settings.email_Support);
        }

        protected void Session_Start(Object sender, EventArgs e)
        {
        }

        protected void Application_BeginRequest(Object sender, EventArgs e)
        {
            if (Request.Url.Host.IndexOf(domain) == -1)
            {
                var uriBuilder = new UriBuilder(Request.Url);
                uriBuilder.Host = Server.MachineName + "." + domain;
                Response.Redirect(uriBuilder.Uri.ToString());
            }
        }

        protected void Application_EndRequest(Object sender, EventArgs e)
        {
        }

        protected void Application_AuthenticateRequest(Object sender, EventArgs e)
        {
        }

        protected void Application_Error(Object sender, EventArgs e)
        {
            var ex = Server.GetLastError();
            Logger.WriteEx(ex);
        }

        protected void Session_End(Object sender, EventArgs e)
        {
        }

        protected void Application_End(Object sender, EventArgs e)
        {
        }
    }
}