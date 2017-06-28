using System.Linq;
using System.Text;
using System.Web;
using System.Web.Optimization;

namespace Lexus.Omotenashi.L3Web
{
    public class RiotTagTransform : IBundleTransform
    {
        internal static string ContentType;
        internal readonly static RiotTagTransform Instance;


        static RiotTagTransform()
        {
            RiotTagTransform.ContentType = "riot/tag";
            RiotTagTransform.Instance = new RiotTagTransform();
        }


        /// <summary> 
        /// Transforms the content in the <see cref="T:System.Web.Optimization.BundleResponse"/> object. 
        /// </summary> 
        /// <param name="context">The bundle context.</param> 
        /// <param name="response">The bundle response.</param> 
        public void Process(BundleContext context, BundleResponse response)
        {
            response.ContentType = RiotTagTransform.ContentType;
        }
    }

    public class BundleConfig
    {
        // Bundling の詳細については、http://go.microsoft.com/fwlink/?LinkId=254725 を参照してください
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryui").Include(
                        "~/Scripts/jquery-ui-{version}.js",
                        "~/Scripts/jquery.ui.touch-punch.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.unobtrusive*",
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/SC9L00401").Include(
                       "~/Scripts/SC9L00401.js"));


            bundles.Add(new ScriptBundle("~/bundles/riot").Include(
                        "~/Scripts/riot+compiler*"));

            // 開発と学習には、Modernizr の開発バージョンを使用します。次に、実稼働の準備が
            // できたら、http://modernizr.com にあるビルド ツールを使用して、必要なテストのみを選択します。
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            // おもてなし共通CSS
            bundles.Add(new StyleBundle("~/Content/css").Include(
                        "~/Content/site.css",
                        "~/Content/Common.css"));

            // L3共通CSS
            bundles.Add(new StyleBundle("~/Content/L3Common").Include(
                        "~/Content/L3Common.css"));

            bundles.Add(new StyleBundle("~/Content/themes/base/css").Include(
                        "~/Content/themes/base/jquery-ui.css",
                        "~/Content/themes/base/core.css",
                        "~/Content/themes/base/resizable.css",
                        "~/Content/themes/base/selectable.css",
                        "~/Content/themes/base/accordion.css",
                        "~/Content/themes/base/autocomplete.css",
                        "~/Content/themes/base/button.css",
                        "~/Content/themes/base/dialog.css",
                        "~/Content/themes/base/slider.css",
                        "~/Content/themes/base/tabs.css",
                        "~/Content/themes/base/datepicker.css",
                        "~/Content/themes/base/progressbar.css",
                        "~/Content/themes/base/theme.css"));

            bundles.Add(new StyleBundle("~/Content/SC9L00401").Include("~/Content/SC9L00401.css"));

            var riotBundle = new Bundle("~/bundles/riot-tags", RiotTagTransform.Instance).Include(
                "~/Scripts/Tag/*.js");
            bundles.Add(riotBundle);

            // 共通JS
            bundles.Add(new ScriptBundle("~/bundles/L3Common").Include(
                "~/Scripts/Common.js",
                "~/Scripts/L3Common2.js"));

            // 詳細画面
            bundles.Add(new StyleBundle("~/Content/SC9L00243").Include(
                "~/Content/SC9L00243.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L00243").Include(
                "~/Scripts/SC9L00243.js",
                "~/Scripts/SC9L00243PopUp.js"));

            // メモ入力ポップアップ
            bundles.Add(new StyleBundle("~/Content/SC9L00248").Include(
                "~/Content/SC9L00248.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L00248").Include(
                "~/Scripts/SC9L00248PopUp.js"));

            // PUSH通知
            bundles.Add(new ScriptBundle("~/bundles/PushNotify").Include(
                "~/Scripts/icrop.push.lexus.js",
                "~/Scripts/L3PushNotification.js"));

            bundles.Add(new ScriptBundle("~/bundles/SC9L30302").Include(
                "~/Scripts/SC9L30302.js"));

            bundles.Add(new ScriptBundle("~/bundles/SC9L30303").Include(
                "~/Scripts/SC9L30303.js"));

            bundles.Add(new ScriptBundle("~/bundles/SC9L30305").Include(
                "~/Scripts/SC9L30305.js"));

            // 統合管理画面
            bundles.Add(new StyleBundle("~/Content/SC9L30332").Include(
                "~/Content/SC9L30332.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L30332").Include(
                "~/Scripts/tab.js",
                "~/Scripts/SC9L30332.js"));

            // フロア管理画面
            bundles.Add(new StyleBundle("~/Content/SC9L30333").Include(
                "~/Content/SC9L30333.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L30333").Include(
                "~/Scripts/tab.js",
                "~/Scripts/SC9L30333.js"));

            // 退店客リスト画面
            bundles.Add(new StyleBundle("~/Content/SC9L30334").Include(
                "~/Content/SC9L30334.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L30334").Include(
                "~/Scripts/tab.js",
                "~/Scripts/SC9L30334.js"));

            // お客様タブ画面
            bundles.Add(new StyleBundle("~/Content/SC9L30336").Include(
                "~/Content/SC9L30336.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L30336").Include(
                "~/Scripts/SC9L30336.js"));

            // お客様チップ画面
            bundles.Add(new StyleBundle("~/Content/SC9L30337").Include(
                "~/Content/SC9L30337.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L30337").Include(
                "~/Scripts/SC9L30337.js"));

            // 戻り時間入力ダイアログ
            bundles.Add(new StyleBundle("~/Content/SC9L30339").Include(
                "~/Content/OC9L00406.css",
                "~/Content/SC9L30339.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L30339").Include(
                "~/Scripts/OC9L00406.js",
                "~/Scripts/SC9L30339.js"));

            // お客様検索ダイアログ
            bundles.Add(new StyleBundle("~/Content/SC9L30342").Include(
                "~/Content/SC9L30342.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L30342").Include(
                "~/Scripts/SC9L30342.js"));

            //SessionStorage共通部品
            bundles.Add(new StyleBundle("~/bundles/SessionStorage").Include(
                "~/Scripts/SessionStorage.js"));
        }
    }
}