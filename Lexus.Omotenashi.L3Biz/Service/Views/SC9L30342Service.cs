using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30342;
using Microsoft.VisualBasic;

namespace Lexus.Omotenashi.L3Biz.Service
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
        /// 正規表現グループ名
        /// </summary>
        private const string TAB_ID = "tabId";

        /// <summary>
        /// 半角カナ
        /// </summary>
        private const VbStrConv NARROW_KANA = VbStrConv.Katakana | VbStrConv.Narrow;

        /// <summary>
        /// 日本語ロケールID
        /// </summary>
        /// <remarks>
        /// AzureのWebサーバが英語OSの為明示的に日本語指定
        /// </remarks>
        private const int JAPANESE = 0x411;

        /// <summary>
        /// 検索モード
        /// </summary>
        public enum SearchMode
        {
            /// <summary>
            /// お客様名称
            /// </summary>
            CstmrName,
            /// <summary>
            /// 登録番号
            /// </summary>
            NoSeiri,
        }
        #endregion

        #region 変数

        /// <summary>
        /// 漢字判定正規表現
        /// </summary>
        private static Regex _kanjiRegex =
            new Regex(@"[\p{IsCJKUnifiedIdeographs}" +
                @"\p{IsCJKCompatibilityIdeographs}" +
                @"\p{IsCJKUnifiedIdeographsExtensionA}]|" +
                @"[\uD840-\uD869][\uDC00-\uDFFF]|\uD869[\uDC00-\uDEDF]");

        #endregion

        #region メソッド
        /// <summary>
        /// お客様検索リスト
        /// </summary>
        /// <param name="cp">共通パラメーター</param>
        /// <param name="mode">検索モード</param>
        /// <param name="keyWord">検索文字列</param>
        /// <returns></returns>
        public SC9L30342Model GetSearchCstmrInfo(CommonParameter cp, SearchMode mode, string keyWord)
        {
            // 会社コード
            if (string.IsNullOrEmpty(cp.cdKaisya))
                throw new ArgumentException("Argument Err (SC9L30342:GetSearchCstmrInfo  cdKaisya)");

            // 店舗コード
            if (string.IsNullOrEmpty(cp.cdTenpo))
                throw new ArgumentException("Argument Err (SC9L30342:GetSearchCstmrInfo  cdTenpo)");

            // 検索ワード
            if (string.IsNullOrEmpty(keyWord))
                throw new ArgumentException("Argument Err (SC9L30342:GetSearchCstmrInfo  keyWord)");

            // 検索開始
            cp.TraceProgress(string.Format("GetSearchCstmrInfo mode:{0}, keyword:{1}", mode.ToString(), keyWord));
            List<SC9L30342_DTO> ldto = null;
            switch (mode)
            {
                case SearchMode.CstmrName:
                    bool isKanji = IsKanji(keyWord);
                    if (isKanji == false)
                    {
                        //検索条件がかな・カナだったとき、ｶﾅに変換する
                        keyWord = ConvertKana(keyWord);
                    }
                    ldto = DbContext.SC9L30342.GetSearchCstmrInfoCstmrName(cp.cdKaisya, cp.cdTenpo, keyWord, isKanji);
                    break;
                case SearchMode.NoSeiri:
                    ldto = DbContext.SC9L30342.GetSearchCstmrInfoNoSeiri(cp.cdKaisya, cp.cdTenpo, keyWord);
                    break;
            }

            var l315mservice = new TVWL315MService(new L0ServiceContext(FUNC_ID, ServiceContext));
            List<TVWL315MModel> l315m = l315mservice.GetAll(cp.cdKaisya, cp.cdTenpo);
            var tabIdRegex = new Regex(string.Format("{0}=(?<{1}>[^&]+)(&|$)", PgConst.QueryParams.Tab, TAB_ID));
            // モデルにセット
            var model = new SC9L30342Model();
            foreach (SC9L30342_DTO data in ldto)
            {
                var obj = new SearchCustomerInfo();
                obj.CdRtt = data.cdRtt;
                obj.NoRchip = data.noChip;
                obj.MjUmokuteki = data.mjUmokuteki;
                obj.KjOkyakum = data.kjOkyakum;
                obj.CdTFloor = data.cdTFloor;
                obj.MjAName = data.cstmrPosition;
                obj.MjNoToroku = data.veNumber;
                if (data.LayoutId != null && data.cstmrPosition != "退店")
                {
                    // レイアウトIDが取得できた場合はパラメータ内の値を上書きする
                    var pivot = data.linkUrl.IndexOf('?');
                    var baseUrl = data.linkUrl.Substring(0, pivot);
                    var collection = HttpUtility.ParseQueryString(data.linkUrl.Substring(pivot, data.linkUrl.Length - pivot));
                    collection[PgConst.QueryParams.Layout] = data.LayoutId;
                    // タブID取得
                    var row = l315m.FirstOrDefault(m =>
                        m.MjVtabUrl.Contains(string.Format("{0}={1}", PgConst.QueryParams.Floor, data.cdTFloor)) &&
                        m.MjVtabUrl.Contains(string.Format("{0}={1}", PgConst.QueryParams.Layout, data.LayoutId)));
                    if (row != null)
                    {
                        var match = tabIdRegex.Match(row.MjVtabUrl);
                        collection[PgConst.QueryParams.Tab] = match.Groups[TAB_ID].Value;
                        obj.Url = baseUrl + "?" + collection.ToString();
                    }
                    else
                    {
                        obj.Url = data.linkUrl;
                    }
                }
                else
                {
                    obj.Url = data.linkUrl;
                }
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
            //漢字が含まれていないか調べる
            return _kanjiRegex.IsMatch(keyword);
        }

        /// <summary>
        /// 検索条件かな・カナ→ｶﾅ変換
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        private string ConvertKana(string keyword)
        {
            return Strings.StrConv(keyword, NARROW_KANA, JAPANESE);
        }

        #endregion

    }
}
