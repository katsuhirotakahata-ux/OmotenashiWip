using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 詳細画面共通ヘッダコントローラ
    /// </summary>
    public class OC9L00229Controller : BaseController<OC9L00229Model>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00229Controller()
            : base(new OC9L00229Model())
        {
        }

        /// <summary>
        /// テスト用ページの表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 詳細画面共通ヘッダ情報の読み込み
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns>詳細画面共通ヘッダ情報</returns>
        [HttpPost]
        public ActionResult Load(decimal? yoyakuCd, decimal? rttCd, decimal? vclCd, decimal? cstmrCd)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. yoyakuCd:{0}, rttCd{1}, cstmrCd:{2}, vclCd:{3}", yoyakuCd, rttCd, cstmrCd, vclCd));

            var headerInfo = this.Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(yoyakuCd, rttCd, cstmrCd, vclCd, UserInfo.CdSyozoTen);
            var content = Content(JsonConvert.SerializeObject(headerInfo), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 詳細画面共通ヘッダを取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns>詳細画面共通ヘッダ情報</returns>
        public OC9L00229Model GetModel(decimal? yoyakuCd, decimal? rttCd, decimal? vclCd, decimal? cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. yoyakuCd:{0}, rttCd{1}, cstmrCd:{2}, vclCd:{3}", yoyakuCd, rttCd, cstmrCd, vclCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00229", this.Context);
            var headerInfo = this.Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(yoyakuCd, rttCd, cstmrCd, vclCd, UserInfo.CdSyozoTen);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return headerInfo;
        }
    }
}