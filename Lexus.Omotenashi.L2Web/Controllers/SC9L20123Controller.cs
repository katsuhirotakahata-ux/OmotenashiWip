using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.L2Biz;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 顧客車両情報検索コントロール
    /// </summary>
    public class SC9L20123Controller : BaseController<SC9L20123Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20123Controller()
            : base(new SC9L20123Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20123";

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
                Log.Info("顧客車両情報検索： 初期表示処理 開始");

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                Log.Info("顧客車両情報検索： 初期表示処理 終了");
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
        public ActionResult Search(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel)
        {
            Model.Detail = this.Context.SC9L20123Service.SearchDetail(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel);
            return PartialView("_Detail", Model);
        }

        /// <summary>
        /// 新規
        /// </summary>
        /// <returns></returns>
        public string Create(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr)
        {
            try
            {
                //チェック
                // 車番エンジン認識陸支名称
                WebServiceUtil.CheckItemValue(rikusimKj, "0001", WebServiceUtil.ItemType.MANDATORY, 4, WebServiceUtil.ValueType.FULLWIDTH);

                // 車番エンジン認識車種区分
                WebServiceUtil.CheckItemValue(noSyasyuKb, "0002", WebServiceUtil.ItemType.MANDATORY, 3, WebServiceUtil.ValueType.HALFWIDTHALPHANUMERIC);

                // 車番エンジン認識業態コード
                WebServiceUtil.CheckItemValue(noGyotaiCd, "0003", WebServiceUtil.ItemType.MANDATORY, 1, WebServiceUtil.ValueType.OTHER);

                // 車番エンジン認識整理番号
                WebServiceUtil.CheckItemValue(noSeiriNo, "0004", WebServiceUtil.ItemType.MANDATORY, 4, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

                WebServiceUtil.CheckItemValue(KnOkyakuse, "0005", WebServiceUtil.ItemType.MANDATORY, 30, WebServiceUtil.ValueType.OTHER);

                WebServiceUtil.CheckItemValue(KnOkyakume, "0006", WebServiceUtil.ItemType.MANDATORY, 30, WebServiceUtil.ValueType.OTHER);

                WebServiceUtil.CheckItemValue(KjOkyakum, "0007", WebServiceUtil.ItemType.MANDATORY, 120, WebServiceUtil.ValueType.OTHER);

                WebServiceUtil.CheckItemValue(NoTel.Replace("-",""), "0008", WebServiceUtil.ItemType.MANDATORY, 20, WebServiceUtil.ValueType.HALFWIDTHALPHANUMERIC);
            }
            catch (L2WebServiceException ex)
            {
                return ex.ResultCode;
            }
            this.Context.SC9L20123Service.CreateNewCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), UserInfo.CdSyain + "@" + UserInfo.CdDealer, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel, CdDcstmr);
            return WebServiceUtil.Succeed;
        }
        #endregion
    }
}
