using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30342;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30342Service _SC9L30342 = null;

        public ISC9L30342Service SC9L30342
        {
            get { return _SC9L30342 ?? (_SC9L30342 = BizProxy<ISC9L30342Service>.Create(new SC9L30342Service((L3ServiceContext)this))); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// お客様検索結果リスト
    /// </summary>
    public class SC9L30342Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30342Service
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30342Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30342";

        /// <summary>
        /// 検索モード
        /// </summary>
        public enum SearchMode 
        { 
            cstmrName = 0,
            noSeiri = 1,
        }
        #endregion

        #region メソッド
        /// <summary>
        /// お客様検索リスト
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="mode"></param>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        public SC9L30342Model GetSearchCstmrInfo(CommonParameter cp, SearchMode mode, string keyWord)
        {
            // 会社コード
            if (string.IsNullOrEmpty(cp.cdKaisya))
                throw new ArgumentException("Argment Err (SC9L30342:GetSearchCstmrInfo  cdKaisya)");

            // 店舗コード
            if (string.IsNullOrEmpty(cp.cdTenpo))
                throw new ArgumentException("Argment Err (SC9L30342:GetSearchCstmrInfo  cdTenpo)");

            // 検索ワード
            if (string.IsNullOrEmpty(keyWord))
                throw new ArgumentException("Argment Err (SC9L30342:GetSearchCstmrInfo  keyWord)");

            // 検索開始
            cp.TraceProgress(string.Format("GetSearchCstmrInfo mode:{0}, keyword:{1}", mode.ToString(), keyWord));
            List<SC9L30342_DTO> ldto = new List<SC9L30342_DTO>();
            switch (mode) 
            { 
                case SearchMode.cstmrName:
                    bool isKanji = IsKanji(keyWord);
                    if (isKanji == false)
                    {
                        //検索条件がかな・カナだったとき、ｶﾅに変換する
                        keyWord = ConvertKana(keyWord);
                    }
                    ldto = this.DbContext.SC9L30342.GetSearchCstmrInfoCstmrName(cp.cdKaisya, cp.cdTenpo, keyWord, isKanji);
                    break;
                case SearchMode.noSeiri:
                    ldto = this.DbContext.SC9L30342.GetSearchCstmrInfoNoSeiri(cp.cdKaisya, cp.cdTenpo, keyWord);
                    break;
            }

            // モデルにセット
            SC9L30342Model model = new SC9L30342Model();
            model.searchCustomers = new List<SearchCustomerInfo>();
            foreach (SC9L30342_DTO data in ldto) 
            {
                SearchCustomerInfo obj = new SearchCustomerInfo();
                obj.CdRtt = data.cdRtt;
                obj.NoRchip = data.noChip;
                obj.MjUmokuteki = data.mjUmokuteki;
                obj.KjOkyakum = data.kjOkyakum;
                obj.CdTFloor = data.cdTFloor;
                obj.MjAName = data.cstmrPosition;
                obj.MjNoToroku = data.veNumber;
                obj.Url = data.linkUrl;
                model.searchCustomers.Add(obj);
            }

            return model;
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
