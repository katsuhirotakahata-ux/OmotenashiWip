using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店者情報モデル
    /// </summary>
    public class OC9L00213VisitorModel
    {
        /// <summary>
        /// 会社コード(kaiyaCd)
        /// </summary>
        public string kaiyaCd { get; set; }

        /// <summary>
        /// 店舗コード(tenpoCd)
        /// </summary>
        public string tenpoCd { get; set; }

        /// <summary>
        /// 来店通知ID(CD_RTT)
        /// </summary>
        public decimal rttCd { get; set; }

        /// <summary>
        /// 顔通知ID(CD_KAOTUTI)
        /// </summary>
        public decimal kaotutiCd { get; set; }

        /// <summary>
        /// 顧客ID(CD_CSTMR)
        /// </summary>
        public decimal cstmrCd { get; set; }

        /// <summary>
        /// お客様カナ姓(KN_OKYAKUSE)
        /// </summary>
        public string okyakuseKn { get; set; }

        /// <summary>
        /// お客様カナ名(KN_OKYAKUME)
        /// </summary>
        public string okyakumeKn { get; set; }

        /// <summary>
        /// お客さま名漢字(KJ_OKYAKUM)
        /// </summary>
        public string okyakumKj { get; set; }

        /// <summary>
        /// 続柄区分(KB_ZOKUGARA)
        /// </summary>
        public int zokugaraKb { get; set; }

        /// <summary>
        /// 顔画像(S)パス(MJ_SKAOIMG)
        /// </summary>
        public string skaoimgMj { get; set; }

        /// <summary>
        /// 顔画像(L)パス(MJ_LKAOIMG)
        /// </summary>
        public string lkaoimgMj { get; set; }

        /// <summary>
        /// 受付ステータス(CD_UKEST)
        /// </summary>
        public int ukestCd { get; set; }

        /// <summary>
        /// ActionFlg(actionFlg)
        /// </summary>
        public int actionFlg { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        public DateTime kentiDt { get; set; }

        /// <summary>
        /// 顧客メモ
        /// </summary>
        public string kokyakuMemo { get; set; }

        /// <summary>
        /// グループID
        /// </summary>
        public string GroupCd { get; set; }

    }
}
