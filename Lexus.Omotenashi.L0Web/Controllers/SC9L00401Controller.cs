using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// メニュー項目情報を保持するクラス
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

    /// <summary>
    /// メニューコントローラー
    /// </summary>
    public class SC9L00401Controller : BaseController<SC9L00401Model>
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00401Controller()
            : base(new SC9L00401Model())
        {
        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly string Success = "0";

            /// <summary>
            /// 必須入力エラー
            /// </summary>
            public static readonly string InputError = "1001";

            /// <summary>
            /// ai21稼働時間外エラー
            /// </summary>
            public static readonly string Ai21Unavailable = "9998";

            /// <summary>
            /// システムエラー
            /// </summary>
            public static readonly string SystemError = "9999";
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 受け取ったメニュー項目情報リストをファイルに保存する
        /// </summary>
        /// <param name="menuItems"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 読込処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Load()
        {
            var watch = Stopwatch.StartNew();

            ActionResult ret;
            SC9L00401Model data = new SC9L00401Model();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                L0ServiceContext l0Context = new L0ServiceContext("SC9L00401", this.Context);

                IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

                // ai21稼働時間外チェック
                bool ai21Usable = ai21Service.IsAi21Usable();

                // ai21稼働時間外の場合、ai21稼働時間外エラーとして結果を返す
                if (!ai21Usable)
                {
                    data.ResultCode = ResultCode.Ai21Unavailable;
                }
                else
                {
                    data.MenuInformationList = l0Context.SC9L00401.GetMenuInformationList(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
                    data.ExternalMenuInformationList = l0Context.SC9L00401.GetExternalMenuInformationList(SC9L00401Service.CommonCode.KaisyaCode, SC9L00401Service.CommonCode.TenpoCode);
                    if (!string.IsNullOrEmpty(data.ExternalMenuInformationList[0].PortalUrl))
                    {
                        data.ExternalMenuInformationList[0].PortalUrl = data.ExternalMenuInformationList[0].PortalUrl + "?CdKaisya=" + UserInfo.CdKaisya + "&CdHanbaiten=" + UserInfo.CdHanbaiten + "&CdSyain=" + UserInfo.CdSyain + "&CdDealer=" + UserInfo.CdDealer;
                    }
                    data.ResultCode = ResultCode.Success;

                    // おもてなし-1004 y.abe 2019/06/04 START
                    data.IsLexus = UserInfo.IsLexus;
                    // おもてなし-1004 y.abe 2019/06/04 END

                    data.NoticeCount = l0Context.SC9L00401.GetNoticeCountService(UserInfo.CdKaisya, UserInfo.CdSyain);
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);

                data.ResultCode = ResultCode.SystemError;
            }

            ret = Content(JsonConvert.SerializeObject(data), "application/json");

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }
        #endregion
    }
}
