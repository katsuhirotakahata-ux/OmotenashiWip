using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 詳細画面共通ヘッダコントローラ
    /// </summary>
    public class OC9L00229Controller : BaseController<OC9L00229Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00229Controller()
            : base(new OC9L00229Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "OC9L00229";
        #endregion

        #region 公開関数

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

            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);
            var headerInfo = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(yoyakuCd, rttCd, cstmrCd, vclCd, UserInfo.CdSyozoTen);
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

            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);
            var headerInfo = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(yoyakuCd, rttCd, cstmrCd, vclCd, UserInfo.CdSyozoTen);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return headerInfo;
        }

        /// <summary>
        /// 登録処理
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        [HttpPost]
        public ActionResult Commit()
        {
            string resultCode = "9999";
            string message = string.Empty;

            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var data = JsonConvert.DeserializeObject<OC9L00229Model>(str);

                Log.Trace("Start");

                // お客様名漢字
                if (Encoding.GetEncoding("Shift_JIS").GetByteCount(data.KjOkyaku) > 120)
                {
                    return Json(new { ResultCode = "9999", Message = Message[Msg.MSG00229001] });
                }

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);

                // トランザクション開始
                this.Context.Start();

                // お客様名漢字更新
                l0Context.DetailCommonHeaderService.UpdateKjOkyakum(data.CdCstmr, data.CdRtt, data.KjOkyaku);

                this.Context.Success();

                // PUSH送信
                string raitenStatus = l0Context.DetailCommonHeaderService.GetRaitenStatus(data.CdRtt);

                Dictionary<string, string> pushParams = new Dictionary<string, string>();

                if (DetailCommonHeaderService.RAITEN_UKETUKE.Equals(raitenStatus))
                {
                    // 来店受付
                    // お客様名変更時にReceptionBoardへの更新Push通知を飛ばす
                    SendNotify("2210", UserInfo.CdKaisya, UserInfo.CdSyozoTen, pushParams);

                }
                else if (DetailCommonHeaderService.RAITEN_CHU.Equals(raitenStatus))
                {
                    // お客様名変更時にCustomerInfoBoardへの更新Push通知を飛ばす
                    pushParams.Add("kaisyaCd", UserInfo.CdKaisya);
                    pushParams.Add("tenpoCd", UserInfo.CdSyozoTen);
                    pushParams.Add("rttCd", data.CdRtt.ToString());
                    pushParams.Add("vclId", data.CdVcl.ToString());

                    l0Context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2040", pushParams);

                    // お客様名変更時にAppleWatchへの更新Push通知を飛ばす
                    // AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する 4260
                    l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, data.CdRtt, false);
                }

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                resultCode = "OK";
                message = string.Empty;
            }
            catch (Exception ex)
            {
                this.Context.Abort();

                Log.Error(ex);
                resultCode = "9999";
                message = ex.Message;
            }

            return Json(new { ResultCode = resultCode, Message = message });
        }

        #endregion


        #region 非公開関数

        /// <summary>
        /// 通知送信処理
        /// </summary>
        private void SendNotify(string pushId, string KaisyaCd, string TenpoCd, Dictionary<string, string> param)
        {
            try
            {
                // 通知送信
                L0ServiceContext context = new L0ServiceContext(FUNC_ID);
                context.GeneralPurposeNotification.Notify(KaisyaCd, TenpoCd, pushId, param);
                Log.Info(String.Format("Push Notify Send Complete (Id:" + pushId + ")"));
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("Push Notify Send Err pushId:{0}, FuncId:{1}, UserID:{2}, ErrMsg:{3}, StackTrace:{4}", pushId, FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
        }

        #endregion
    }
}