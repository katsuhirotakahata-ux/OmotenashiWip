using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz;
using Lexus.Omotenashi.L2Biz.Service;
using System.Text.RegularExpressions;
using System.Text;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// スタッフ連絡先管理画面コントロール
    /// </summary>
    public class SC9L20138Controller : BaseController<SC9L20138Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20138Controller()
            : base(new SC9L20138Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20138";

        /// <summary>
        /// 検索タイプ:0：削除
        /// </summary>
        private const string SEARCH_TYPE_DEL = "0";

        /// <summary>
        /// 検索タイプ:1：非通知
        /// </summary>
        private const string SEARCH_TYPE_NON = "1";

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                Log.Info("スタッフ連絡先管理画面： 初期表示処理 開始");

                //引数：画面表示モード
                this.Model = this.Context.SC9L20138Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.CdKaisya = UserInfo.CdKaisya;
                    this.Model.CdTenpo = UserInfo.CdSyozoTen.PadRight(3, ' ');
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                Log.Info("スタッフ連絡先管理画面： 初期表示処理 終了");
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        /// <summary>
        /// 検索
        /// </summary>
        /// <returns></returns>
        public ActionResult SearchInfo(string name)
        {
            Model = this.Context.SC9L20138Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), name);
            return PartialView("_Detail", Model);
        }

        /// <summary>
        /// スタッフマスタを更新する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syainCd">社員コード</param>
        /// <param name="mjMail">ﾒｰﾙｱﾄﾞﾚｽ</param>
        /// <param name="cdPeasyain">ペア社員</param>
        /// <param name="cdYakusyoku">役職</param>
        /// <param name="kbKmailumu">休日メール送信有無区分</param>
        /// <param name="name">氏名検索条件</param>
        /// <returns>処理結果</returns>
        public ActionResult UpdateStaffInfo(string syainCd, string mjMail, string cdPeasyain, string cdYakusyoku, string kbKmailumu, string name)
        {
            this.Context.Start();
            try
            {
                this.Context.SC9L20138Service.UpdateStaffInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), syainCd, mjMail, cdPeasyain, cdYakusyoku, kbKmailumu);
                Model = this.Context.SC9L20138Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), name);

                this.Context.Success();
            }
            catch (Exception)
            {
                this.Context.Abort();
                throw;
            }

            return PartialView("_Detail", Model);
        }
        #endregion
    }
}
