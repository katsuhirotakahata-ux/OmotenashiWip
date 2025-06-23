using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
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
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="nameChangeFlgScreen">名前編集フラグ（画面単位の名前編集可否）</param>
        /// <returns>詳細画面共通ヘッダ情報</returns>
        [HttpPost]
        public ActionResult Load(decimal? yoyakuCd, decimal? rttCd, decimal? vclCd, decimal? cstmrCd, string nameChangeFlgScreen)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. yoyakuCd:{0}, rttCd{1}, cstmrCd:{2}, vclCd:{3}", yoyakuCd, rttCd, cstmrCd, vclCd));

            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);
            var headerInfo = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(yoyakuCd, rttCd, cstmrCd, vclCd, UserInfo.CdSyozoTen, nameChangeFlgScreen);
            var content = Content(JsonConvert.SerializeObject(headerInfo), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 詳細画面共通ヘッダを取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="nameChangeFlgScreen">名前編集フラグ（画面単位の名前編集可否）</param>
        /// <returns>詳細画面共通ヘッダ情報</returns>
        public OC9L00229Model GetModel(decimal? yoyakuCd, decimal? rttCd, decimal? vclCd, decimal? cstmrCd, string nameChangeFlgScreen)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. yoyakuCd:{0}, rttCd{1}, cstmrCd:{2}, vclCd:{3}", yoyakuCd, rttCd, cstmrCd, vclCd));

            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);
            var headerInfo = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(yoyakuCd, rttCd, cstmrCd, vclCd, UserInfo.CdSyozoTen, nameChangeFlgScreen);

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

            string jsonStr = string.Empty;

            try
            {
                var watch = Stopwatch.StartNew();
                jsonStr = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var data = JsonConvert.DeserializeObject<OC9L00229Model>(jsonStr);

                Log.Trace("Start");

                // お客様名漢字
                if (Encoding.GetEncoding("Shift_JIS").GetByteCount(data.KjOkyakuMeigi) > 120)
                {
                    return Json(new { ResultCode = "9999", Message = Message[Msg.MSG00229001] });
                }

                string knOkyakuse = string.Empty;
                string knOkyakume = string.Empty;

                if (!string.IsNullOrEmpty(data.KnOkyakuMeigi))
                {
                    int index = data.KnOkyakuMeigi.IndexOf(' ');
                    if (index == -1)
                    {
                        knOkyakuse = data.KnOkyakuMeigi;
                    }
                    else
                    {
                        knOkyakuse = data.KnOkyakuMeigi.Substring(0, index);
                        knOkyakume = data.KnOkyakuMeigi.Substring(index + 1);
                    }
                }

                // カナ氏名（姓）
                if (!string.IsNullOrEmpty(knOkyakuse))
                {
                    Regex regex = new Regex(@"^[\p{IsKatakana}\u31F0-\u31FF\u3099-\u309C\uFF65-\uFF9F]+$");
                    if (!regex.IsMatch(knOkyakuse))
                    {
                        return Json(new { ResultCode = "9999", Message = Message[Msg.MSG20123006] });
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(knOkyakuse) > 30)
                    {
                        return Json(new { ResultCode = "9999", Message = Message[Msg.MSG20123007] });
                    }
                }

                // カナ氏名（名）
                if (!string.IsNullOrEmpty(knOkyakume))
                {
                    Regex regex = new Regex(@"^[\p{IsKatakana}\u31F0-\u31FF\u3099-\u309C\uFF65-\uFF9F]+$");
                    if (!regex.IsMatch(knOkyakume))
                    {
                        return Json(new { ResultCode = "9999", Message = Message[Msg.MSG20123008] });
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(knOkyakume) > 30)
                    {
                        return Json(new { ResultCode = "9999", Message = Message[Msg.MSG20123009] });
                    }
                }

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);

                // トランザクション開始
                this.Context.Start();

                // お客様名漢字更新
                l0Context.DetailCommonHeaderService.UpdateKjOkyakum(data.CdCstmr, data.CdRtt, data.KjOkyakuMeigi, knOkyakuse, knOkyakume);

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

                // お客様名変更時にCustomerInfoBoardへの更新Push通知を飛ばす
                pushParams.Add("kaisyaCd", UserInfo.CdKaisya);
                pushParams.Add("tenpoCd", UserInfo.CdSyozoTen);
                pushParams.Add("rttCd", data.CdRtt.ToString());
                pushParams.Add("vclId", data.CdVcl.ToString());
                pushParams.Add("mjKanjimei", data.KjOkyakuMeigi);

                SendNotify("4280", UserInfo.CdKaisya, UserInfo.CdSyozoTen, pushParams);

                // お客様名変更時にAppleWatchへの更新Push通知を飛ばす 4260
                l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyRestoreCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, data.CdRtt);

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                resultCode = "OK";
                message = string.Empty;
            }
            catch (Exception ex)
            {
                this.Context.Abort();

                Log.Error(ex);
                Log.Error("お客様氏名更新失敗データ:" + jsonStr);
                resultCode = "9999";
                message = WebUtil.GetErrorMessage(2, "お客様氏名", string.Empty);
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
                L0ServiceContext context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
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