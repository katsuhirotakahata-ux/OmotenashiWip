using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using System.Diagnostics;
using System.Web.Mvc;
using System.Configuration;
using System.Collections.Generic;
using System.Reflection;
using System;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L09819Controller : BaseController<SC9L09819Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09819Controller()
            : base(new SC9L09819Model())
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
            /// 通信エラー
            /// </summary>
            public static readonly string SystemError = "9999";

        }

        /// <summary>
        /// 通知可能項目
        /// </summary>
        public readonly string[] NoticeMasterList = {
            "",
            "{2}…車番(ナンバーのみ) {3}…車番(すべて) {4}…来店目的 {5}…留意事項",
            "{4}…来店目的 {6}…エリア・座席 {8}…呈茶お好み {9}…前回呈茶後経過時間",
            "{2}…車番(ナンバーのみ) {3}…車番(すべて) {4}…来店目的 {6}…エリア・座席 {7}…完了予定",
            "{2}…車番(ナンバーのみ) {3}…車番(すべて) {4}…来店目的 {6}…エリア・座席 {7}…完了予定",
            "{2}…車番(ナンバーのみ) {3}…車番(すべて) {4}…来店目的 {6}…エリア・座席",
            "{4}…来店目的 {6}…エリア・座席 {9}…前回呈茶後経過時間",
            "{2}…車番(ナンバーのみ) {3}…車番(すべて) {4}…来店目的 {5}…留意事項"
        };

        /// <summary>
        /// LTCフラグ(ON)
        /// </summary>
        private const string LTCFLG = "1";

        #endregion

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L09819";

        /// <summary>
        /// Index
        /// </summary>
        /// <returns></returns>

        public ActionResult Index()
        {
            // 共通パラメータ
            CommonParameter cp = new CommonParameter(MethodBase.GetCurrentMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
            Log.Trace(cp.TraceStart());

            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // LTCフラグの取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FuncId, this.UserInfo.CdHanbaiten);
                var data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("CD_LTCFLG");
                Model.LtcFlg = (LTCFLG).Equals(data["CD_LTCFLG"].ToString()) ? "LTC" : null;

                // マスタリストの取得
                Model.IncomeMasterList = this.Context.SC9L09819.GetIncomeMasterList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, Model.LtcFlg);
                Model.NoticeMasterList = this.NoticeMasterList;
                Model.ErrExChar = Message[Msg.MSG09819001];
                Model.ErrNoRef = Message[Msg.MSG09819002];
                Model.ErrUpdate = Message[Msg.MSG09819003];

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

                return View(Model);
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
        /// <param name="updateList">更新リスト</param>
        /// <returns>ResultCode</returns>
        [HttpPost]
        public ActionResult Commit(List<SC9L09819IncomeMasterList> updateList)
        {
            var watch = Stopwatch.StartNew();

            string resCode = ResultCode.Success;

            try
            {
                // LTCフラグの取得
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FuncId, this.UserInfo.CdHanbaiten);
                var data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("CD_LTCFLG");
                var LtcFlg = data["CD_LTCFLG"].ToString();

                // データ登録
                this.Context.SC9L09819.SetIncomeMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, LtcFlg, FuncId , updateList);
            }
            catch (Exception e)
            {
                // ログの出力
                Log.Error(e);
                Log.Error(e.StackTrace);
                resCode = ResultCode.SystemError;
            }

            return Json(new { ResultCode = resCode });
        }
    }
}
