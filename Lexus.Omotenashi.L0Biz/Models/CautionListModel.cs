using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 留意事項統合モデル
    /// </summary>
    public class CautionListModel
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 編集モード(0:編集不可, 1:編集可)
        /// </summary>
        public int EditMode { get; set; }

        /// <summary>
        /// 留意事項入力マスタリスト
        /// </summary>
        public List<CautionMasterModel> CautionMasterList { get; set; }

        /// <summary>
        /// 留意事項リスト
        /// </summary>
        public List<CautionModel> CautionList { get; set; }
    }
}
