using System;
using System.Collections.Generic;
using System.Web.UI;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30334;
using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3Biz.Service
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public class SC9L30334Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30334Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30334Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30334";
        #endregion

        #region メンバ変数


        #endregion

        #region 共通処理

        #endregion


        #region メソッド
        /// <summary>
        /// 退店情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, name: お名前, responsible: 担当SC, model: 車種, registrationNumber: 登録NO, visitPurpose: 来店目的, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <returns></returns>
        public SC9L30334Model GetViewInfo(string cdKaisya, string cdTenpo, string sortTarget, string order, DateTime dateFrom, DateTime dateTo, int page)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetViewInfo  cdTenpo)");
            }
            //並び替え対象
            if (string.IsNullOrEmpty(sortTarget))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetViewInfo  sortTarget)");
            }
            //並び順
            if (string.IsNullOrEmpty(order))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetViewInfo  order)");
            }


            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30334_Visitor_DTO> customerList = this.DbContext.SC9L30334.GetAllClosedCustomer(cdKaisya, cdTenpo, sortTarget, order, dateFrom, dateTo, page);
            int CountClosedCustomer = this.DbContext.SC9L30334.CountClosedCustomer(cdKaisya, cdTenpo, sortTarget, order, null, null, null, null, null, dateFrom, dateTo);

            SC9L30334Model ResultData = new SC9L30334Model();
            ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.Result = ReturnCode.SUCCESS;
            ResultData.CountClosedCustomer = CountClosedCustomer;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 退店客リスト検索取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, name: お名前, responsible: 担当SC, model: 車種, registrationNumber: 登録NO, visitPurpose: 来店目的, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="searchTarget">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <returns></returns>
        public SC9L30334Model GetViewInfo(string cdKaisya, string cdTenpo, string sortTarget, string order, int searchTarget, string word, DateTime dateFrom, DateTime dateTo, int page)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetSearchViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetSearchViewInfo  cdTenpo)");
            }
            //並び替え対象
            if (string.IsNullOrEmpty(sortTarget))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetSearchViewInfo  sortTarget)");
            }
            //並び順
            if (string.IsNullOrEmpty(order))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetSearchViewInfo  order)");
            }

            //検索条件漢字チェック
            bool? isKanji = null;

            if (!string.IsNullOrEmpty(word))
            {
                isKanji = IsKanji(word);
            }

            if (isKanji == false)
            {
                //検索条件がかな・カナだったとき、ｶﾅに変換する
                word = ConvertKana(word);
            }



            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30334_Visitor_DTO> customerList = this.DbContext.SC9L30334.GetSearchClosedCustomer(cdKaisya, cdTenpo, sortTarget, order, searchTarget, word, isKanji, dateFrom, dateTo, page);
            int CountClosedCustomer = this.DbContext.SC9L30334.CountClosedCustomer(cdKaisya, cdTenpo, sortTarget, order, searchTarget, word, null, null, isKanji, dateFrom, dateTo);

            SC9L30334Model ResultData = new SC9L30334Model();
            ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.Result = ReturnCode.SUCCESS;
            ResultData.CountClosedCustomer = CountClosedCustomer;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 退店客リスト検索取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, name: お名前, responsible: 担当SC, model: 車種, registrationNumber: 登録NO, visitPurpose: 来店目的, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="searchTarget">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <returns></returns>
        public SC9L30334Model GetViewInfo(string cdKaisya, string cdTenpo, string sortTarget, string order, int searchTarget, string word, decimal rttId, decimal chipNo, DateTime dateFrom, DateTime dateTo, int page)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetSearchViewInfo  cdKaisya)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetSearchViewInfo  cdTenpo)");
            }
            //並び替え対象
            if (string.IsNullOrEmpty(sortTarget))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetSearchViewInfo  sortTarget)");
            }
            //並び順
            if (string.IsNullOrEmpty(order))
            {
                throw new ArgumentException("Argment Err (SC9L30334:GetSearchViewInfo  order)");
            }

            //検索条件漢字チェック
            bool? isKanji = null;

            if (!string.IsNullOrEmpty(word))
            {
                isKanji = IsKanji(word);
            }

            if (isKanji == false)
            {
                //検索条件がかな・カナだったとき、ｶﾅに変換する
                word = ConvertKana(word);
            }


            // 顧客・車両Noを検索
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetViewInfo"));
            List<SC9L30334_Visitor_DTO> customerList = this.DbContext.SC9L30334.GetSearchClosedCustomer(cdKaisya, cdTenpo, sortTarget, order, searchTarget, word, rttId, chipNo, isKanji, dateFrom, dateTo, page);
            int CountClosedCustomer = this.DbContext.SC9L30334.CountClosedCustomer(cdKaisya, cdTenpo, sortTarget, order, searchTarget, word, rttId, chipNo, isKanji, dateFrom, dateTo);

            SC9L30334Model ResultData = new SC9L30334Model();
            ResultData.setParameter(cdKaisya, cdTenpo, customerList);
            ResultData.Result = ReturnCode.SUCCESS;
            ResultData.CountClosedCustomer = CountClosedCustomer;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ResultData;
        }

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>
        public int RegistOutside(CommonParameter cp, RegistOutside ro)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            var ret = ServiceContext.visitorTenpoOut.Set(cp, ro);
            if (ret == ReturnCode.SUCCESS)
            {
                return ReturnCode.SUCCESS;
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetPushNofityNo()
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            Dictionary<string, string> ret = new Dictionary<string, string>();

            ret.Add(PushNotify.ID.VISITOR_TENPO_OUT_TAITEN.ToInt32().ToString(), "VISITOR_TENPO_OUT_TAITEN"); //To:退店リスト[SC9L30334] 4190
            ret.Add(PushNotify.ID.WASH_STATUS_UPDATE.ToInt32().ToString(), PushNotify.ID.WASH_STATUS_UPDATE.ToString());
            ret.Add(PushNotify.ID.WASH_WAIT_TIME_UPDATE.ToInt32().ToString(), PushNotify.ID.WASH_WAIT_TIME_UPDATE.ToString());
            ret.Add(PushNotify.ID.WORK_STATUS_UPDATE.ToInt32().ToString(), PushNotify.ID.WORK_STATUS_UPDATE.ToString());
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// 検索条件漢字判別
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private bool IsKanji(string keyword)
        {
            bool isKanji = false;
            //漢字が含まれていないか調べる
            if (System.Text.RegularExpressions.Regex.IsMatch(keyword,
                @"[\p{IsCJKUnifiedIdeographs}" +
                @"\p{IsCJKCompatibilityIdeographs}" +
                @"\p{IsCJKUnifiedIdeographsExtensionA}]|" +
                @"[\uD840-\uD869][\uDC00-\uDFFF]|\uD869[\uDC00-\uDEDF]"))
            {
                isKanji = true;
            }

            return isKanji;
        }

        /// <summary>
        /// 検索条件かな・カナ→ｶﾅ変換
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private string ConvertKana(string keyword)
        {
            return Microsoft.VisualBasic.Strings.StrConv(keyword, Microsoft.VisualBasic.VbStrConv.Katakana | Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
        }

        #endregion
    }
}
