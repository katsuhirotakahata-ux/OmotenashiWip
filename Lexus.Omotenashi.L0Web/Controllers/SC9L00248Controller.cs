using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// メモ情報登録・編集コントローラ
    /// </summary>
    public class SC9L00248Controller : BaseController<SC9L00248Model>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00248Controller()
            : base(new SC9L00248Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L00248";

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // モデル作成
                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                // パラメータ取得
                this.Model.CdRtt = GetId("rttId");
                this.Model.ChipNo = GetId("chipNo");
                this.Model.VclCd = GetId("cdVcl");
                this.Model.CstmrCd = GetId("cdCstmr");
                this.Model.BackUrl = Request["backUrl"];

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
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
                var data = JsonConvert.DeserializeObject<SC9L00248Model>(str);

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);

                // トランザクション開始
                this.Context.Start();

                l0Context.TransferOfService.CommitTransferOfList(data.TransferOfList);

                this.Context.Success();

                // PUSH送信
                Dictionary<string, string> pushParams = new Dictionary<string, string>();
//                SendNotify("2150", UserInfo.CdKaisya, UserInfo.CdSyozoTen, pushParams);

                pushParams.Add("kaisyaCd", UserInfo.CdKaisya);
                pushParams.Add("tenpoCd", UserInfo.CdSyozoTen);
                pushParams.Add("rttCd", data.CdRtt.ToString());
                pushParams.Add("vclId", data.VclCd.ToString());

                SendNotify("4240", UserInfo.CdKaisya, UserInfo.CdSyozoTen, pushParams);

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

        /// <summary>
        /// データを読み込みます。
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>Jsonデータ</returns>
        public ActionResult LoadAll(decimal cstmrCd, decimal vclCd, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cstmrCd:{0}, vclCd:{1}, rttCd:{2}", cstmrCd, vclCd, rttCd));

            // データ取得
            L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);
            var model = new SC9L00248Model();
            string kaisyaCd = UserInfo.CdKaisya;
            string tenpoCd = UserInfo.CdSyozoTen;

            model.TransferOfList = l0Context.TransferOfService.LoadTransferOfList(kaisyaCd, tenpoCd, cstmrCd, vclCd, DateTime.Now.ToString("yyyyMMdd"), rttCd, 1);

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }
        #endregion

        #region 非公開関数

        /// <summary>
        /// リクエストの各種IDを数値で取得します。
        /// </summary>
        /// <param name="name">パラメータ名</param>
        /// <returns></returns>
        private decimal GetId(string name)
        {
            decimal result = 0;
            if (decimal.TryParse(Request[name], out result))
            {
                return result;
            }
            return 0;
        }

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
