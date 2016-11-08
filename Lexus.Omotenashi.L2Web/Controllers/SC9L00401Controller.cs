using Lexus.Omotenashi.L0Biz.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// メニュー項目情報を保持Bするクラス
    /// </summary>
    public class HeaderMenuItem
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "checked")]
        public bool Checked { get; set; }

        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "url")]
        public string Url { get; set; }

        [JsonProperty(PropertyName = "isBasicMenu")]
        public bool IsBasicMenu { get; set; }
    }

    public class SC9L00401Controller : BaseController<UserInfo>
    {
        public SC9L00401Controller()
            : base(new UserInfo())
        {
        }

        /// <summary>
        /// 受け取ったメニュー項目情報リストをファイルに保存する
        /// </summary>
        /// <param name="menuItems"></param>
        /// <returns></returns>
        [HttpPost]
        public object Index(HeaderMenuItem[] menuItems)
        {
            string fileName = Server.MapPath("~/HeaderMenu.html");
            using (StreamWriter sr = new StreamWriter(fileName, false, Encoding.UTF8))
            {
                sr.WriteLine("<ul>");
                foreach (var item in menuItems)
                {
                    string c = "";
                    if (item.IsBasicMenu)
                    {
                        c = "basic-menu";
                    }
                    if (item.Checked)
                    {
                        if (string.IsNullOrEmpty(c) == false)
                        {
                            c = c + " ";
                        }
                        c = c + "checked-menu";
                    }

                    string s;
                    s = (string.IsNullOrEmpty(c)) ? "<li>" : "<li class=\"" + c + "\">";
                    s = s + "<a href=\"" + item.Url + "\">" + item.Name + "</a></li>";
                    sr.WriteLine(s);
                }
                sr.WriteLine("</ul>");
            }

            return "OK";
        }
    }
}
