using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class GoyomeiListModel
    {
        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 来店受付ID
        /// </summary>
        public decimal CdRtuke { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予定時間
        /// </summary>
        public string TmYotei { get; set; }

        /// <summary>
        /// 編集モード(0:編集不可, 1:編集可)
        /// </summary>
        public int EditMode { get; set; }

        /// <summary>
        /// ご用命入力補助マスタリスト
        /// </summary>
        public List<GoyomeiMasterModel> GoyomeiMasterList { get; set; }

        /// <summary>
        /// ご用命リスト
        /// </summary>
        public List<GoyomeiModel> GoyomeiList { get; set; }

        /// <summary>
        /// ご用命表示リスト
        /// </summary>
        public List<GoyomeiModel> GoyomeiViewList { get; set; }

    }
}
