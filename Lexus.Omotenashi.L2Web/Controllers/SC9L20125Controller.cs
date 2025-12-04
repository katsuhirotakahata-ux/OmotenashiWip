using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 非通知設定管理画面 コントローラ
    /// </summary>
    public class SC9L20125Controller : BaseController<SC9L20125Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20125Controller()
            : base(new SC9L20125Model())
        {

        }
		 
	    #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20125";

        #endregion

        #region 公開関数

        /// <summary>
        /// 非通知設定管理画面表示
        /// </summary>
        /// <returns>ActionResult</returns>
        public ActionResult Index()
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
            try
            {
                // モデル作成
                this.Model = this.Context.SC9L20125Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                // Push
                this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdHanbaiten +  UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');

                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.UserInfo.CdHanbaiten);
                var data = l0Context.GetRiyouHanbaitenMasterService.GetConfigValue("MJ_COMMONSVNAME");
                this.Model.commonSvName = data["MJ_COMMONSVNAME"].ToString();

            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return View(this.Model);
        }

        /// <summary>
        /// 検索処理
        /// </summary>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="memo">メモ</param>
        /// <param name="regNumber">登録番号</param>
        /// <returns>ActionResult</returns>
        [HttpPost]
        public ActionResult Search(string nonNotifyType, string memo, string regNumber)
        {
            // Ajax以外の場合、何もしない
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            try
            {

                string logParam = string.Format("param:nonNotifyType=[{0}], memo=[{1}], regNumber=[{2}]", nonNotifyType, memo, regNumber);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, logParam));

                // モデル作成
                this.Model = this.Context.SC9L20125Service.GetSearchData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, nonNotifyType, memo, regNumber);

            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_NonNotifyList", this.Model);
        }

        /// <summary>
        /// 非通知車両情報の削除処理
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="memo">メモ</param>
        /// <param name="regNumber">登録番号</param>
        /// <returns>ActionResult</returns>
        public ActionResult Delete(decimal htsyaryoCd, string nonNotifyType, string memo, string regNumber)
        {
            // Ajax以外の場合、何もしない
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            try
            {
                string logParam = string.Format("param:htsyaryoCd=[{0}], nonNotifyType=[{1}], memo=[{2}], regNumber=[{3}]"
                    , htsyaryoCd, nonNotifyType, memo, regNumber);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, logParam));

                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 来店通知情報の取得
                SC9L20125VisitInfoModel visData = this.Context.SC9L20125Service.GetRaitenTuti(htsyaryoCd);

                if (visData != null)
                {
                    // 戻し先の受付ｽﾃｰﾀｽを取得する
                    string uketukeStatus = l0Context.ReceptionService.GetUndoUketukeStatus(visData.CdRtt);

                    // 来店通知情報を更新
                    this.Context.SC9L20125Service.UpdateRaitenTuti(visData.CdRtt, uketukeStatus);

                    // 洗車予約情報の復元処理
                    l0Context.ReceptionService.CarWashReservReviveRttChip(visData.CdRtt);

                    // 非通知解除した場合にCustomerInfoBoardのチップを復活させる
                    l0Context.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, VisitorChipService.OPERATION.RESTORE, visData.CdRtt, visData.CdCstmr);
                }

                // 非通知車両情報を削除
                this.Context.SC9L20125Service.DeleteNonNotifyVcl(htsyaryoCd);

                // 再検索
                this.Model = this.Context.SC9L20125Service.GetSearchData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, nonNotifyType, memo, regNumber);

                // トランザクション終了[コミット]
                this.Context.Success();

                // Push処理
                this.Context.SC9L20125Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, visData);

            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_NonNotifyList", this.Model);
        }

        #endregion
    }
}
