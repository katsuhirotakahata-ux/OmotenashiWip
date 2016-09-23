using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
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
            try
            {
                Log.Info(" 初期表示処理 開始");

                // モデル作成
                this.Model = this.Context.SC9L20125Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                Log.Info(" 初期表示処理 終了");

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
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
            try
            {
                // Ajax以外の場合、何もしない
                if (!Request.IsAjaxRequest())
                {
                    return new EmptyResult();
                }

                string logParam = string.Format("param:rttCdhtsyaryoCd=[{0}], rttCdhtsyaryoCd=[{1}], rttCdhtsyaryoCd=[{2}]", nonNotifyType, memo, regNumber);
                Log.Info(" 検索処理 開始" + logParam);

                // モデル作成
                this.Model = this.Context.SC9L20125Service.GetSearchData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, nonNotifyType, memo, regNumber);

                Log.Info(" 検索処理 終了");

                return PartialView("_NonNotifyList", this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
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
            try
            {
                // Ajax以外の場合、何もしない
                if (!Request.IsAjaxRequest())
                {
                    Log.Info(" 非通知車両情報の削除処理 開始");
                    return new EmptyResult();
                }

                string logParam = string.Format("param:rttCdhtsyaryoCd=[{0}]", htsyaryoCd);

                Log.Info(" 非通知車両情報の削除処理 開始" + logParam);

                // 非通知車両情報を登録
                this.Context.SC9L20125Service.DeleteNonNotifyVcl(htsyaryoCd);

                // Push通知
                this.Context.SC9L20125Service.SendPush();

                // 再検索
                this.Model = this.Context.SC9L20125Service.GetSearchData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, nonNotifyType, memo, regNumber);

                Log.Info(" 非通知車両情報の削除処理 終了");

                return PartialView("_NonNotifyList", this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        #endregion
    }
}
