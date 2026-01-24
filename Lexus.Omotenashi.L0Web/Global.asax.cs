using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Lexus.Omotenashi.L0Web
{
    // メモ: IIS6 または IIS7 のクラシック モードの詳細については、
    // http://go.microsoft.com/?LinkId=9394801 を参照してください

    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();

            WebApiConfig.Register(GlobalConfiguration.Configuration);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        // ★追加：ASMX(/WebService) への未認証アクセス時の「ログインへ302」を止めて401にする
        protected void Application_EndRequest()
        {
            var ctx = HttpContext.Current;
            if (ctx == null) return;

            // IIS上の実パス（/WebService/xxx.asmx 等）
            var path = (ctx.Request.Path ?? "").ToLowerInvariant();

            // /WebService 配下だけ対象（必要なら条件を WebService.asmx のみに絞ってもOK）
            if (!path.StartsWith("/webservice/")) return;

            // Forms認証が未認証時にログインへ飛ばすと 302 になるので、それを 401 に差し替える
            if (ctx.Response.StatusCode == 302)
            {
                var location = ctx.Response.RedirectLocation ?? "";
                var loc = location.ToLowerInvariant();

                // loginUrl が DummyLogin/Login のため、それへのリダイレクトなら止める
                // ※ AtscLogin/Login などに切り替わる可能性があるなら両方見る
                if (loc.Contains("/dummylogin/login") || loc.Contains("/atsclogin/login"))
                {
                    // 302を401に置換（APIとして正しい動き）
                    ctx.Response.Clear();
                    ctx.Response.StatusCode = 401;
                    ctx.Response.TrySkipIisCustomErrors = true;


                    // Response.End は ThreadAbortException を起こし得るので避け、CompleteRequest を使う
                    ctx.ApplicationInstance.CompleteRequest();
                }
            }
        }

        protected void Application_End()
        {
            //発生したSQLログを同期書き込み
            LogManager.GetInstance().LogsWriteSync();
        }
    }
}