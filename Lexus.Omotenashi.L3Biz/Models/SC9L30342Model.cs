using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;

namespace Lexus.Omotenashi.L3Biz.Models
{
    #region 顧客情報リスト
    /// <summary>
    /// 検索結果情報
    /// </summary>
    public class SC9L30342Model
    {

        /// <summary>
        /// 検索結果顧客情報
        /// </summary>
        public List<SearchCustomerInfo> searchCustomers { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30342Model()
        {
            searchCustomers = new List<SearchCustomerInfo>();
        }

    }
    #endregion



    #region 顧客情報
    /// <summary>
    /// 検索結果顧客情報
    /// </summary>
    public class SearchCustomerInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal NoRchip { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 車番
        /// </summary>
        public string MjNoToroku { get; set; }

        /// <summary>
        /// 受付時来店目的名称
        /// </summary>
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// エリア名
        /// </summary>
        public string MjAName { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string CdTFloor { get; set; }

        /// <summary>
        /// Url
        /// </summary>
        public string Url { get; set; }

    }
    #endregion
}