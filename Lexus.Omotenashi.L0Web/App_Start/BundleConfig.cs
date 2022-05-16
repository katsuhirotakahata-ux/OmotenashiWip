using System.Web;
using System.Web.Optimization;

namespace Lexus.Omotenashi.L0Web
{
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

            // 開発と学習には、Modernizr の開発バージョンを使用します。次に、実稼働の準備が
            // できたら、http://modernizr.com にあるビルド ツールを使用して、必要なテストのみを選択します。
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                        "~/Content/site.css",
                        "~/Content/Common.css"));

            bundles.Add(new StyleBundle("~/Content/themes/base/css").Include(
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

            bundles.Add(new StyleBundle("~/Content/SC9L00251").Include(
                "~/Content/SC9L00251.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L00251").Include(
                "~/Scripts/SC9L00251.js"));

            bundles.Add(new StyleBundle("~/Content/SC9L00253").Include(
                "~/Content/OC9L00406.css",
                "~/Content/SC9L00253.css"));
            bundles.Add(new ScriptBundle("~/bundles/SC9L00253").Include(
                "~/Scripts/OC9L00406.js",
                "~/Scripts/SC9L00253.js"));
        }
    }
}