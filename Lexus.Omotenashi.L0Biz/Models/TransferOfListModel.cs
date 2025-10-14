using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class TransferOfListModel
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
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 編集モード(0:編集不可, 1:編集可)
        /// </summary>
        public int EditMode { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 申し送り入力マスタリスト
        /// </summary>
        public List<TransferOfMasterModel> TransferOfMasterList { get; set; }

        /// <summary>
        /// 申し送りリスト
        /// </summary>
        public List<TransferOfModel> TransferOfList { get; set; }
    }
}
