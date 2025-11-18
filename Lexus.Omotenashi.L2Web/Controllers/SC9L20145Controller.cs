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
    /// 非通知設定管理(顔認証)画面コントロール
    /// </summary>
    public class SC9L20145Controller : BaseController<SC9L20145Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20145Controller()
            : base(new SC9L20145Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20145";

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
                Log.Info("非通知設定管理(顔認証)画面： 初期表示処理 開始");

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdHanbaiten + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //引数：画面表示モード
                this.Model.Detail = this.Context.SC9L20145Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));

                this.Model.MSG20145001 = Message[Msg.MSG20145001];

                Log.Info("非通知設定管理(顔認証)画面： 初期表示処理 終了");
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
        public ActionResult SearchFaceInfo(string searchType)
        {
            Model.Detail = this.Context.SC9L20145Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), searchType);
            return PartialView("_Detail", Model);
        }

        /// <summary>
        /// 取消
        /// </summary>
        /// <returns></returns>
        public ActionResult ResetFaceInfo(string searchType, string[] KaoTutiIdList, string[] KaoTourokuIdList, string[] KaoTouHttIdList)
        {
            this.Context.Start();
            try
            {
                for (int index = 0; index < KaoTutiIdList.Length; index++)
                {
                    this.Context.SC9L20145Service.Reset(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), searchType, KaoTutiIdList[index], KaoTourokuIdList[index], KaoTouHttIdList[index]);
                }

                Model.Detail = this.Context.SC9L20145Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), searchType);
                L0ServiceContext l0SvcCnt = new L0ServiceContext("SC9L20145", this.Context);
                if (searchType == SEARCH_TYPE_DEL)
                {
                    l0SvcCnt.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), "2280", null);
                }
                else
                {
                    l0SvcCnt.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), "2290", null);
                }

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
