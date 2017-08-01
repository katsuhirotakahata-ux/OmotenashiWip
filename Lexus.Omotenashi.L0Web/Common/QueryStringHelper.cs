using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;

namespace Lexus.Omotenashi.Common.Util
{
    public static class QueryStringHelper
    {
        private static string GetPath(string path)
        {
            var physicalPath = HostingEnvironment.MapPath(path);
            var modified = File.GetLastWriteTime(physicalPath);
            return path + "?" + modified.ToString("yyyyMMddHHmm");
        }

        public static IHtmlString Css(this HtmlHelper helper, string path)
        {
            var script = new TagBuilder("link");
            script.MergeAttribute("href", GetPath(UrlHelper.GenerateContentUrl(path, helper.ViewContext.HttpContext)));
            script.MergeAttribute("rel", "stylesheet");
            return MvcHtmlString.Create(script.ToString(TagRenderMode.SelfClosing));
        }

        public static IHtmlString Js(this HtmlHelper helper, string path)
        {
            var script = new TagBuilder("script");
            script.MergeAttribute("src", GetPath(UrlHelper.GenerateContentUrl(path, helper.ViewContext.HttpContext)));
            return MvcHtmlString.Create(script.ToString());
        }
    }
}